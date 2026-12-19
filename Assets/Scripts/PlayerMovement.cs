using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] public float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float jumpSpeed = 6f;
    [SerializeField, Range(0.5f, 1f)] private float crouchScale = 0.6f;

    private Rigidbody body;
    private Vector3 direction;
    private Collider playerCollider;
    private Vector3 standingScale;
    private float standingHeight;
    private bool grounded, jumpRequested, crouchHeld, crouching;
    private readonly Collider[] obstacles = new Collider[16];

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.freezeRotation = true;
        foreach (var candidate in GetComponents<Collider>())
        {
            if (!candidate.enabled || candidate.isTrigger) continue;
            playerCollider = candidate;
            break;
        }
        if (playerCollider == null)
            playerCollider = gameObject.AddComponent<CapsuleCollider>();
        standingScale = transform.localScale;
        standingHeight = playerCollider.bounds.size.y;
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // Houd de diagonale snelheid gelijk aan de rechte snelheid.
        direction = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
        jumpRequested |= Input.GetKeyDown(KeyCode.Space);
        crouchHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
    }

    private void FixedUpdate()
    {
        if (crouchHeld != crouching && (crouchHeld || CanStand()))
            SetCrouching(crouchHeld);

        Vector3 velocity = direction * moveSpeed;
        velocity.y = jumpRequested && grounded ? jumpSpeed : body.linearVelocity.y;
        body.linearVelocity = velocity;
        jumpRequested = false;
        grounded = false;
    }

    private void OnCollisionEnter(Collision collision) => CheckGround(collision);
    private void OnCollisionStay(Collision collision) => CheckGround(collision);

    private void CheckGround(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.65f)
                grounded = true;
        }
    }

    private void SetCrouching(bool value)
    {
        // Houd de voeten op dezelfde hoogte, ook bij een pivot in het midden.
        float bottom = playerCollider.bounds.min.y;
        Vector3 scale = standingScale;
        if (value) scale.y *= crouchScale;
        transform.localScale = scale;
        body.position += Vector3.up * (bottom - playerCollider.bounds.min.y);
        crouching = value;
    }

    private bool CanStand()
    {
        Bounds bounds = playerCollider.bounds;
        float extraHeight = standingHeight - bounds.size.y;
        if (extraHeight <= 0f) return true;

        Vector3 center = bounds.center + Vector3.up * (standingHeight * 0.5f);
        Vector3 halfSize = new Vector3(bounds.extents.x, extraHeight * 0.5f, bounds.extents.z);
        int count = Physics.OverlapBoxNonAlloc(center, halfSize, obstacles,
            Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if (obstacles[i].attachedRigidbody != body) return false;
        }
        return count < obstacles.Length;
    }
}

