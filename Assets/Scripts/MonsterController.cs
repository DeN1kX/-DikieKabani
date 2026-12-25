using UnityEngine;
using UnityEngine.Audio;

public class MonsterController : MonoBehaviour
{
    public Transform player;
    public Transform[] points;
    public GameObject model;
    public float stayTime = 10f;
    public float hideTime = 8f;
    public float dangerDistance = 6f;
    public float damage = 5f;
    public float damageDelay = 1f;
    public float damageInterval = 1f;
    bool visible;
    float timer;
    float dangerTimer;
    int lastPoint = -1;
    PlayerCondition playerCondition;
    public AudioClip appearSound;
    AudioSource audioSource;


    void Start()
    {
        playerCondition = player.GetComponentInParent<PlayerCondition>();
        audioSource = GetComponent<AudioSource>();
        Hide();
    }


    void Update()
    {
        if (playerCondition.IsDead) return;

        timer = timer - Time.deltaTime;
        if (timer <= 0)
        {
            if (visible) Hide();
            else Show();
        }


        if (visible)
        {
            LookAtPlayer();
            CheckDamage();
        }
    }


    void Show()
    {

        int index = Random.Range(0, points.Length);
        while (index == lastPoint && points.Length > 1)
        {
            index = Random.Range(0, points.Length);
        }
        lastPoint = index;

        transform.position = points[index].position;
        model.SetActive(true);
        visible = true;
        timer = stayTime;


        if (audioSource != null && appearSound != null)
        {
            audioSource.PlayOneShot(appearSound);
        }
    }


    void Hide()
    {
        model.SetActive(false);
        visible = false;
        dangerTimer = damageDelay;
        timer = hideTime;
    }
    void LookAtPlayer()
    {
        Vector3 flat = new Vector3(player.position.x, transform.position.y, player.position.z);
        if (flat != transform.position) transform.LookAt(flat);
    }

    void CheckDamage()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance < dangerDistance)
        {
            dangerTimer = dangerTimer - Time.deltaTime;
            if (dangerTimer <= 0)
            {
                playerCondition.TakeDamage(damage);
                dangerTimer = damageInterval;
            }
        }
        else
        {
            dangerTimer = damageDelay;
        }
    }

}