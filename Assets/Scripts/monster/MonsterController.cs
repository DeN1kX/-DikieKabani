using UnityEngine;
using System.Collections.Generic;

public class MonsterController : MonoBehaviour
{
    // что монстр делает сейчас
    enum State { Patrol, Chase, Search, Return }
    State state = State.Patrol;

    public Transform player;
    public Transform[] points;          // точки патруля (в комнатах, на поворотах, у лестниц)

    public float walkSpeed = 2f;
    public float chaseSpeed = 4f;
    public float waitTime = 2f;         // сколько стоит на точке патруля
    public float searchTime = 4f;       // сколько ищет игрока на месте

    public float viewDistance = 10f;
    public float viewAngle = 45f;       // угол в каждую сторону от взгляда
    public float hearDistance = 8f;     // на каком расстоянии слышит бегущего игрока

    public float attackDistance = 1.5f;
    public float attackDamage = 34f;
    public float stunTime = 3f;         // пауза после удара: игрок успевает убежать

    int number = 0;                     // номер точки, к которой идём
    bool waiting;                       // стоим на точке?
    float waitTimer;
    float searchTimer;
    float stunTimer;
    Vector3 lastSeen;                   // где в последний раз видели игрока
    List<Vector3> trail = new List<Vector3>();   // "хлебные крошки": где был монстр во время погони

    Renderer rend;
    CharacterController playerBody;
    PlayerController playerController;
    PlayerCondition playerCondition;
    DamageEffect damageEffect;

    void Start()
    {
        rend = GetComponent<Renderer>();
        playerBody = player.GetComponentInParent<CharacterController>();
        playerController = player.GetComponentInParent<PlayerController>();
        playerCondition = player.GetComponentInParent<PlayerCondition>();
        damageEffect = FindFirstObjectByType<DamageEffect>();
    }

    void Update()
    {
        // игрок мёртв: монстр ничего не делает
        if (playerCondition.IsDead) return;

        // пауза после удара
        stunTimer = stunTimer - Time.deltaTime;
        if (stunTimer > 0)
        {
            rend.material.color = Color.magenta;
            return;
        }

        if (CanSeePlayer())
        {
            // погоня началась из патруля: начинаем записывать путь
            if (state == State.Patrol)
            {
                trail.Clear();
                trail.Add(transform.position);
            }
            state = State.Chase;
            lastSeen = PlayerCenter();
        }
        else if (state == State.Chase)
        {
            // потеряли игрока
            state = State.Search;
            searchTimer = searchTime;
        }
        else if (PlayerIsLoud())
        {
            // услышал бег: стоит и поворачивается к игроку
            LookFlat(player.position);
            return;
        }

        if (state == State.Patrol) Patrol();
        if (state == State.Chase) Chase();
        if (state == State.Search) Search();
        if (state == State.Return) ReturnToPost();
    }

    void Patrol()
    {
        rend.material.color = Color.white;
        if (points.Length == 0) return;

        // стоим на точке и осматриваемся
        if (waiting)
        {
            transform.Rotate(0, 60 * Time.deltaTime, 0);
            waitTimer = waitTimer - Time.deltaTime;
            if (waitTimer <= 0)
            {
                waiting = false;
                number = (number + 1) % points.Length;   // следующая точка по кругу
            }
            return;
        }

        // идём к текущей точке
        Vector3 target = points[number].position;
        MoveTo(target, walkSpeed);

        if (Vector3.Distance(transform.position, target) < 0.2f)
        {
            waiting = true;
            waitTimer = waitTime;
        }
    }

    void Chase()
    {
        rend.material.color = Color.red;
        AddTrail();
        Vector3 target = PlayerCenter();

        if (Vector3.Distance(transform.position, target) < attackDistance)
        {
            // рядом: бьём и замираем
            LookFlat(target);
            playerCondition.TakeDamage(attackDamage);
            if (damageEffect != null) damageEffect.Flash();
            stunTimer = stunTime;
        }
        else
        {
            MoveTo(target, chaseSpeed);
        }
    }

    void Search()
    {
        rend.material.color = Color.yellow;

        // идём туда, где видели игрока
        if (Vector3.Distance(transform.position, lastSeen) > 0.5f)
        {
            AddTrail();
            MoveTo(lastSeen, chaseSpeed);
            return;
        }

        // пришли: осматриваемся
        transform.Rotate(0, 90 * Time.deltaTime, 0);
        searchTimer = searchTimer - Time.deltaTime;
        if (searchTimer <= 0) state = State.Return;
    }

    void ReturnToPost()
    {
        rend.material.color = Color.white;

        // крошки закончились: мы там, где началась погоня
        if (trail.Count == 0)
        {
            state = State.Patrol;   // продолжаем патруль с той же точки
            return;
        }

        // идём к последней крошке (назад по своему же пути)
        Vector3 target = trail[trail.Count - 1];
        MoveTo(target, walkSpeed);

        // дошли: выбрасываем эту крошку и идём к следующей
        if (Vector3.Distance(transform.position, target) < 0.2f)
        {
            trail.RemoveAt(trail.Count - 1);
        }
    }

    // кладём крошку, если отошли от предыдущей больше чем на метр
    void AddTrail()
    {
        if (trail.Count == 0 || Vector3.Distance(transform.position, trail[trail.Count - 1]) > 0.5f)
        {
            trail.Add(transform.position);
        }
    }

    bool CanSeePlayer()
    {
        Vector3 eyes = transform.position + Vector3.up * 0.5f;
        Vector3 direction = PlayerCenter() - eyes;

        // 1. далеко?
        if (direction.magnitude > viewDistance) return false;

        // 2. не в конусе?
        if (Vector3.Angle(transform.forward, direction) > viewAngle) return false;

        // 3. стена? смотрим, что луч заденет первым
        RaycastHit hit;
        if (Physics.Raycast(eyes, direction.normalized, out hit, direction.magnitude + 1f, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform.IsChildOf(player);
        }
        return false;
    }

    // игрок бежит и находится близко
    bool PlayerIsLoud()
    {
        if (!playerController.IsSprinting) return false;
        if (playerBody.velocity.magnitude < 0.5f) return false;
        return Vector3.Distance(transform.position, player.position) < hearDistance;
    }

    // центр тела игрока (на любой высоте, в том числе на лестнице)
    Vector3 PlayerCenter()
    {
        return playerBody.bounds.center;
    }

    // повернуться к цели (только по горизонтали)
    void LookFlat(Vector3 target)
    {
        Vector3 flat = new Vector3(target.x, transform.position.y, target.z);
        if (flat != transform.position) transform.LookAt(flat);
    }

    // повернуться к цели и сделать шаг
    void MoveTo(Vector3 target, float speed)
    {
        LookFlat(target);
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    // жёлтые линии: угол обзора (виден, когда монстр выделен)
    void OnDrawGizmosSelected()
    {
        Vector3 eyes = transform.position + Vector3.up * 0.5f;
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(eyes, Quaternion.Euler(0, -viewAngle, 0) * transform.forward * viewDistance);
        Gizmos.DrawRay(eyes, Quaternion.Euler(0, viewAngle, 0) * transform.forward * viewDistance);
    }
}