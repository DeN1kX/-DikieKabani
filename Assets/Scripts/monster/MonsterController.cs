using UnityEngine;
using UnityEngine.AI;

public class MonsterController : MonoBehaviour
{
    // что монстр делает прямо сейчас
    enum State { Patrol, Chase, Search }
    State state = State.Patrol;

    public Transform player;
    public Transform[] rooms;           // по одной точке в центре каждой комнаты

    public float walkSpeed = 2f;        // скорость обычной ходьбы
    public float chaseSpeed = 4f;       // скорость погони

    public float viewDistance = 15f;
    public float hearDistance = 8f;     // на каком расстоянии слышит бегущего игрока
    public float viewAngle = 45f;       // угол в каждую сторону (конус = 90)
    public float playerHeight = 1f;     // высота "груди" игрока

    public float waitTime = 1.5f;       // сколько осматривается на каждой точке
    public float searchTime = 4f;       // сколько ищет игрока на месте

    public int wanderTimes = 3;        // сколько случайных точек обходит в комнате
    public float roomRadius = 10f;       // радиус комнаты
    public float wallDistance = 1.5f;   // не выбирает точки ближе этого расстояния к стенам
    public float minStepDistance = 4f;  // новая точка не ближе этого расстояния от монстра
    public float huntChance = 0.6f;     // шанс идти в комнату, где игрок (от 0 до 1)

    public float attackDistance = 1.5f; // с какого расстояния бьёт
    public float attackDamage = 34f;    // сколько урона наносит
    public float attackCooldown = 1.5f; // пауза между ударами (секунды)
    public float stunTime = 3f;         //  сколько стоит после удара, пока игрок убегает
    PlayerCondition playerCondition;
    PlayerController playerController;  // чтобы знать, бежит ли игрок
    CharacterController playerBody;     // чтобы знать, двигается ли игрок
    DamageEffect damageEffect;          // красный эффект по краям экрана

    NavMeshAgent agent;
    Renderer rend;
    Vector3 lastSeen;
    float waitTimer;
    float searchTimer;
    float attackTimer;
    float stunTimer;                    //  таймер паузы после удара
    bool waiting;
    int currentRoom;
    int wanderCount;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = GetComponent<Renderer>();

        // ищем здоровье игрока (на самом игроке или рядом с ним)
        playerCondition = player.GetComponentInParent<PlayerCondition>();
        if (playerCondition == null)
        {
            playerCondition = player.GetComponentInChildren<PlayerCondition>();
        }
        if (playerCondition == null)
        {
            Debug.LogError("У игрока не найден скрипт PlayerCondition!");
        }

        // для слуха: бежит ли игрок и двигается ли он
        playerController = player.GetComponentInParent<PlayerController>();
        playerBody = player.GetComponentInParent<CharacterController>();

        // красный эффект при ударе
        damageEffect = FindFirstObjectByType<DamageEffect>();

        GoToRoom(NearestRoom(transform.position));
    }

    void Update()
    {
        // игрок мёртв: монстр останавливается
        if (playerCondition != null && playerCondition.IsDead)
        {
            agent.isStopped = true;
            return;
        }

        // таймеры
        attackTimer = attackTimer - Time.deltaTime;
        stunTimer = stunTimer - Time.deltaTime;

        bool sees = CanSeePlayer();
        bool hears = CanHearPlayer();

        if (sees || hears)
        {
            state = State.Chase;
            lastSeen = player.position;
        }
        else if (state == State.Chase)
        {
            state = State.Search;
            searchTimer = searchTime;
            agent.speed = chaseSpeed;
            agent.SetDestination(lastSeen);
        }

        // после удара монстр стоит на месте и даёт игроку убежать
        if (stunTimer > 0)
        {
            agent.isStopped = true;
            rend.material.color = Color.magenta;
            return;
        }
        agent.isStopped = false;

        if (state == State.Patrol) Patrol();
        if (state == State.Chase) Chase();
        if (state == State.Search) Search();
    }

    void Patrol()
    {
        rend.material.color = Color.white;
        agent.speed = walkSpeed;

        if (rooms.Length == 0) return;

        if (waiting)
        {
            transform.Rotate(0, 60 * Time.deltaTime, 0);
            waitTimer = waitTimer - Time.deltaTime;

            if (waitTimer <= 0)
            {
                waiting = false;
                NextStep();
            }
            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            waiting = true;
            waitTimer = waitTime;
        }
    }

    void Chase()
    {
        rend.material.color = Color.red;
        agent.speed = chaseSpeed;

        float distance = Vector3.Distance(transform.position, player.position);

        // игрок рядом: останавливаемся и бьём
        if (distance < attackDistance)
        {
            agent.SetDestination(transform.position); // стоим на месте

            // поворачиваемся к игроку (только по горизонтали)
            Vector3 look = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(look);

            if (attackTimer <= 0)
            {
                Attack();
                attackTimer = attackCooldown; // пауза до следующего удара
                stunTimer = stunTime;         // и монстр замирает, игрок может бежать
            }
        }
        else
        {
            // игрок далеко: бежим к нему
            agent.SetDestination(player.position);
        }
    }

    void Attack()
    {
        if (playerCondition != null)
        {
            playerCondition.TakeDamage(attackDamage);
            Debug.Log("Монстр ударил! Здоровье игрока: " + playerCondition.CurrentHealth);
        }

        // красная вспышка по краям экрана
        if (damageEffect != null)
        {
            damageEffect.Flash();
        }
    }

    void Search()
    {
        rend.material.color = Color.yellow;

        if (agent.pathPending || agent.remainingDistance > 0.5f)
        {
            return;
        }

        transform.Rotate(0, 90 * Time.deltaTime, 0);
        searchTimer = searchTimer - Time.deltaTime;

        if (searchTimer <= 0)
        {
            state = State.Patrol;
            GoToRoom(NearestRoom(transform.position));
        }
    }

    void GoToRoom(int index)
    {
        if (rooms.Length == 0) return;

        currentRoom = index;
        wanderCount = 0;
        waiting = false;
        agent.SetDestination(rooms[index].position);
    }

    void NextStep()
    {
        if (wanderCount >= wanderTimes)
        {
            GoToRoom(ChooseNextRoom());
            return;
        }

        wanderCount = wanderCount + 1;
        agent.SetDestination(RandomPointInRoom());
    }

    int ChooseNextRoom()
    {
        if (Random.value < huntChance)
        {
            return NearestRoom(player.position);
        }

        if (rooms.Length == 1) return 0;

        int index = Random.Range(0, rooms.Length);
        while (index == currentRoom)
        {
            index = Random.Range(0, rooms.Length);
        }
        return index;
    }

    int NearestRoom(Vector3 position)
    {
        int best = 0;
        float bestDistance = Mathf.Infinity;

        for (int i = 0; i < rooms.Length; i++)
        {
            float distance = Vector3.Distance(position, rooms[i].position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }
        return best;
    }

    // случайная точка внутри комнаты: достижимая, не у стены и не рядом с монстром
    Vector3 RandomPointInRoom()
    {
        Vector3 center = rooms[currentRoom].position;

        for (int i = 0; i < 30; i++)
        {
            Vector3 random = center + Random.insideUnitSphere * roomRadius;
            random.y = center.y;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(random, out hit, 2f, NavMesh.AllAreas))
            {
                // слишком близко к монстру? пробуем другую точку
                if (Vector3.Distance(hit.position, transform.position) < minStepDistance)
                {
                    continue;
                }

                // слишком близко к стене? пробуем другую точку
                NavMeshHit edge;
                if (NavMesh.FindClosestEdge(hit.position, out edge, NavMesh.AllAreas))
                {
                    if (edge.distance < wallDistance)
                    {
                        continue;
                    }
                }

                // до точки можно дойти?
                NavMeshPath path = new NavMeshPath();
                if (agent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete)
                {
                    return hit.position;
                }
            }
        }

        // ничего не нашли, идём в центр
        return center;
    }
    // слышит ли монстр игрока: игрок бежит и находится близко
    bool CanHearPlayer()
    {
        if (playerController == null || playerBody == null)
        {
            return false;
        }

        // игрок не бежит: тихо
        if (!playerController.IsSprinting)
        {
            return false;
        }

        // игрок зажал бег, но стоит на месте: тоже тихо
        if (playerBody.velocity.magnitude < 0.5f)
        {
            return false;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        return distance < hearDistance;
    }

    bool CanSeePlayer()
    {
        if (player == null)
        {
            return false;
        }

        Vector3 eyes = transform.position + Vector3.up * 0.5f;
        Vector3 target = player.position + Vector3.up * playerHeight;

        // если у игрока есть коллайдер, целимся в его центр
        Collider col = player.GetComponentInChildren<Collider>();
        if (col != null)
        {
            target = col.bounds.center;
        }

        Vector3 direction = target - eyes;

        // 1. далеко
        if (direction.magnitude > viewDistance)
        {
            return false;
        }

        // 2. не в конусе
        if (Vector3.Angle(transform.forward, direction) > viewAngle)
        {
            return false;
        }

        // 3. пускаем луч и смотрим, что он задел ПЕРВЫМ
        RaycastHit hit;
        if (Physics.Raycast(eyes, direction.normalized, out hit, direction.magnitude + 1f, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform.IsChildOf(player);
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 eyes = transform.position + Vector3.up * 0.5f;
        Vector3 left = Quaternion.Euler(0, -viewAngle, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle, 0) * transform.forward;
        Gizmos.DrawRay(eyes, left * viewDistance);
        Gizmos.DrawRay(eyes, right * viewDistance);
    }
}