using UnityEngine;

// Trap that reacts to the player: waits until they enter its hallway, warns, fires, then reloads.
public class Arrow : MonoBehaviour
{
    enum State {Armed, Warning, Flying, Reloading}

    [SerializeField] private State state = State.Armed; // Visible in the Inspector for debugging.
    public float speed = 4.0f;
    public float warningTime = 0.9f;
    public float reloadTime = 1.2f;
    public float endX = -6.6f;
    public float sightHeight = 1.2f;

    Vector3 start;
    float timer;
    Transform player;
    Collider2D hitbox;
    SpriteRenderer[] sprites;
    Color[] colors;

    void Start()
    {
        start = transform.position;
        player = FindFirstObjectByType<PlayerPlatformMove>().transform;
        hitbox = GetComponent<Collider2D>();
        hitbox.enabled = false;
        sprites = GetComponentsInChildren<SpriteRenderer>();
        colors = System.Array.ConvertAll(sprites, s => s.color);
    }

    void FixedUpdate()
    {
        timer += Time.deltaTime;

        switch (state)
        {
            case State.Armed:
                if (PlayerInHallway())
                {
                    AudioManager.Play("sfx_warning");
                    ChangeState(State.Warning);
                }
                break;

            case State.Warning:
                // Slides out of the wall and blinks before it can hurt anyone.
                transform.position = start + Vector3.left * Mathf.Lerp(0f, 1.2f, timer / warningTime);
                Tint(Mathf.Repeat(timer, 0.2f) < 0.1f);
                if (timer >= warningTime)
                {
                    Tint(false);
                    hitbox.enabled = true;
                    AudioManager.Play("sfx_shoot");
                    ChangeState(State.Flying);
                }
                break;

            case State.Flying:
                transform.position += Vector3.left * speed * GameStatManager.Difficulty * Time.deltaTime;
                if (transform.position.x <= endX)
                {
                    hitbox.enabled = false;
                    transform.position = start;
                    ChangeState(State.Reloading);
                }
                break;

            case State.Reloading:
                if (timer >= reloadTime) ChangeState(State.Armed);
                break;
        }
    }

    bool PlayerInHallway()
    {
        return player.position.x < start.x && Mathf.Abs(player.position.y - start.y) < sightHeight;
    }

    void ChangeState(State next)
    {
        state = next;
        timer = 0f;
    }

    void Tint(bool warning)
    {
        for (int i = 0; i < sprites.Length; i++)
            sprites[i].color = warning ? Color.white : colors[i];
    }
}
