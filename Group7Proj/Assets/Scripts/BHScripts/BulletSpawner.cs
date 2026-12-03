using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    enum SpawnerType {Aim, Spin, Straight}
    enum SentryState {Track, Lock, Fire, Cooldown}

    [SerializeField] private SpawnerType spawnerType;
    [SerializeField] private float firingRate;
    [SerializeField] private float rotationSpeed;

    [Header("Aim type only")]
    [SerializeField] private SentryState sentryState = SentryState.Track; // Visible in the Inspector for debugging.
    [SerializeField] private float trackTime = 0.8f;
    [SerializeField] private float lockTime = 0.4f;
    [SerializeField] private float cooldownTime = 0.6f;
    [SerializeField] private float turnSpeed = 240f;
    [SerializeField] private LineRenderer warningLine;

    public GameObject bullet;
    public float bulletTime;
    public float speed = 5f;
    public float bulletCount;

    private float timer = 0f;
    private int shotsFired;
    private Transform player;

    void Start()
    {
        if (spawnerType == SpawnerType.Aim)
            player = FindFirstObjectByType<BHPlayerHitDetection>().transform;
    }

    void Update()
    {
        timer += Time.deltaTime * GameStatManager.Difficulty;

        if (spawnerType == SpawnerType.Aim)
        {
            UpdateSentry();
        }
        else if (timer >= firingRate)
        {
            if (spawnerType == SpawnerType.Spin)
                transform.eulerAngles = new Vector3(0f, 0f, transform.eulerAngles.z + rotationSpeed);
            StandardFire();
            timer = 0;
        }
    }

    // Track the player, lock onto a line, fire a burst down it, cool down, repeat.
    private void UpdateSentry()
    {
        switch (sentryState)
        {
            case SentryState.Track:
                Vector2 toPlayer = player.position - transform.position;
                Quaternion aim = Quaternion.Euler(0f, 0f, Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, aim, turnSpeed * Time.deltaTime);
                if (timer >= trackTime)
                {
                    warningLine.enabled = true;
                    AudioManager.Play("sfx_warning");
                    ChangeState(SentryState.Lock);
                }
                break;

            case SentryState.Lock:
                if (timer >= lockTime)
                {
                    warningLine.enabled = false;
                    shotsFired = 0;
                    ChangeState(SentryState.Fire);
                }
                break;

            case SentryState.Fire:
                if (timer >= firingRate)
                {
                    StandardFire();
                    AudioManager.Play("sfx_shoot");
                    timer = 0f;
                    if (++shotsFired >= bulletCount) ChangeState(SentryState.Cooldown);
                }
                break;

            case SentryState.Cooldown:
                if (timer >= cooldownTime) ChangeState(SentryState.Track);
                break;
        }
    }

    private void ChangeState(SentryState next)
    {
        sentryState = next;
        timer = 0f;
    }

    private void StandardFire(){
        if(bullet){
            Bullet spawned = Instantiate(bullet, transform.position, transform.rotation).GetComponent<Bullet>();
            spawned.speed = speed * GameStatManager.Difficulty;
            spawned.bulletTime = bulletTime;
        }
    }
}
