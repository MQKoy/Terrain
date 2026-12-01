using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
public class TerrainCharacter : MonoBehaviour
{
    [SerializeField] private MovementSettings normalSettings = new MovementSettings();
    [SerializeField] private float groundCheckDistance = 0.08f;

    private readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private MovementSettings current;
    private float input;
    private bool jumpQueued;
    private bool isGrounded;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        current = normalSettings;
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        input = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input += 1f;
        if (keyboard.spaceKey.wasPressedThisFrame) jumpQueued = true;
#else
        input = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space)) jumpQueued = true;
#endif
    }

    private void FixedUpdate()
    {
        current = DetectTerrain();
        Move();
        Jump();
    }

    private MovementSettings DetectTerrain()
    {
        isGrounded = false;

        if (body.linearVelocity.y > 0.1f) return normalSettings;

        ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
        int count = bodyCollider.Cast(Vector2.down, filter, hits, groundCheckDistance);

        TerrainZone chosen = null;
        float closest = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            if (hits[i].normal.y < 0.7f) continue; // ignore walls
            isGrounded = true;

            float centreX = body.position.x;
            float distance = Mathf.Abs(hits[i].collider.ClosestPoint(body.position).x - centreX);
            if (distance < closest)
            {
                closest = distance;
                chosen = hits[i].collider.GetComponent<TerrainZone>();
            }
        }

        return chosen != null ? chosen.settings : normalSettings;
    }

    private void Move()
    {
        float velocityX = body.linearVelocity.x;
        float targetSpeed = current.maxSpeed * input + current.windSpeed;
        float accel = ChooseAccel(velocityX);

        float nextVelocityX = Mathf.MoveTowards(velocityX, targetSpeed, accel * Time.fixedDeltaTime);

        float force = body.mass * (nextVelocityX - velocityX) / Time.fixedDeltaTime;
        body.AddForce(Vector2.right * force, ForceMode2D.Force);
    }

    private float ChooseAccel(float velocityX)
    {
        if (Mathf.Approximately(input, 0f))
            return current.Deceleration;

        bool isTurning = Mathf.Abs(velocityX) > 0.1f && input * velocityX < 0f;
        return isTurning ? current.TurnRate : current.Acceleration;
    }

    private void Jump()
    {
        if (jumpQueued && isGrounded)
        {
            float change = current.jumpSpeed - body.linearVelocity.y;
            body.AddForce(Vector2.up * change * body.mass, ForceMode2D.Impulse);
        }
        jumpQueued = false;
    }

    private void OnGUI()
    {
        if (current == null) return;

        string text =
            $"Settings: {current.name}\n" +
            $"Speed X: {body.linearVelocity.x:F2}\n" +
            $"Max speed: {current.maxSpeed}\n" +
            $"Acceleration: {current.Acceleration:F1}\n" +
            $"Deceleration: {current.Deceleration:F1}\n" +
            $"Turn rate: {current.TurnRate:F1}\n" +
            $"Jump speed: {current.jumpSpeed}\n" +
            $"Wind speed: {current.windSpeed}\n" +
            $"Grounded: {isGrounded}";

        GUI.Box(new Rect(10, 10, 220, 170), text);
    }
}
