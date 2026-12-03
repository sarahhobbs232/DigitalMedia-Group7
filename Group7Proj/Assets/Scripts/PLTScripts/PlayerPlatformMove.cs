using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerPlatformMove : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    public float jumpHeight = 8.33f; // Upward speed in units per second.
    public Rigidbody2D rb;
    public InputActionReference move;

    Vector2 movement;
    // Jump still works if pressed slightly after leaving a ledge or slightly before landing.
    const float JumpLeeway = 0.1f;
    float lastGroundedTime = -1f;
    float lastJumpPress = -1f;
    ContactFilter2D groundFilter;

    public PlatformManager manager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Only surfaces facing up count as ground, so walls and ceilings don't reset the jump.
        groundFilter.SetNormalAngle(45f, 135f);

        // Without this, holding a direction against a wall sticks the player to it.
        rb.sharedMaterial = new PhysicsMaterial2D { friction = 0f, bounciness = 0f };
        rb.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        movement = move.action.ReadValue<Vector2>();
        //jumping = move.action.ReadValue<KeyControl>();

    }

    void FixedUpdate()
    {
        if (rb.IsTouching(groundFilter)) lastGroundedTime = Time.time;
        TryJump();
        rb.linearVelocityX = movement.x * 100 * moveSpeed * Time.deltaTime;
    }

    public void OnJump()
    {
        if (Time.timeScale == 0f) return;

        lastJumpPress = Time.time;
        TryJump();
    }

    void TryJump()
    {
        if (Time.time - lastGroundedTime > JumpLeeway || Time.time - lastJumpPress > JumpLeeway) return;

        lastGroundedTime = -1f;
        lastJumpPress = -1f;
        rb.linearVelocityY = jumpHeight;
        AudioManager.Play("sfx_jump");
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Hazard") manager.Finish(false);
        if (other.tag == "Victory") manager.Finish(true);
    }
}
