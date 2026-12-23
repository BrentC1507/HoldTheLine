using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] public float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float jumpSpeed = 6f;
    [SerializeField, Range(0.5f, 1f)] private float crouchScale = 0.8f;

    [SerializeField, Range(1f, 2.5f)] float jumpTempo = 1.65f;
    [SerializeField, Range(1f, 2f)] float fallMultiplier = 1.35f;
    private Rigidbody body;
    private ThirdPersonCamera view;
    private Vector3 direction;
    private Collider playerCollider;
    public bool Grounded => grounded;
    public bool Crouching => crouching;
    public float CameraDrop => crouching ? standingHeight * (1f - crouchScale) : 0f;
    private CapsuleCollider capsule;
    private Vector3 standingCenter;
    private float fullHeight;
    private float standingHeight;
    private bool grounded, jumpRequested, crouchHeld, crouching;
    private readonly Collider[] obstacles = new Collider[16];

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.freezeRotation = true;
        view = GetComponentInChildren<ThirdPersonCamera>();
        foreach (var candidate in GetComponents<Collider>())
        {
            if (!candidate.enabled || candidate.isTrigger) continue;
            playerCollider = candidate;
            break;
        }
        if (playerCollider == null)
            playerCollider = gameObject.AddComponent<CapsuleCollider>();
        capsule = playerCollider as CapsuleCollider;
        if (capsule != null)
        {
            standingCenter = capsule.center;
            fullHeight = capsule.height;
        }
        body.sleepThreshold = 0f;
        standingHeight = playerCollider.bounds.size.y;
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // Houd de diagonale snelheid gelijk aan de rechte snelheid.
        direction = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
        if (view != null && view.isActiveAndEnabled) direction = view.Heading * direction;
        jumpRequested |= Input.GetKeyDown(KeyCode.Space);
        crouchHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
    }

    private void FixedUpdate()
    {
        if (crouchHeld != crouching && (crouchHeld || CanStand()))
            SetCrouching(crouchHeld);

        Vector3 velocity = direction * moveSpeed * (crouching ? .45f : 1f);
        // Compress the flight time while retaining the original jump height.
        bool takeoff = jumpRequested && grounded;
        float dt = Time.fixedDeltaTime;
        float gravity = -Physics.gravity.y;
        float acceleration = gravity * jumpTempo * jumpTempo;
        velocity.y = takeoff ? jumpSpeed * jumpTempo + .5f * acceleration * dt : body.linearVelocity.y;
        if (takeoff || !grounded)
        {
            if (velocity.y < 0f) acceleration *= fallMultiplier;
            // Unity already applies gravity once per physics step.
            velocity.y -= (acceleration - gravity) * dt;
        }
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
        if (capsule == null) return;
        float height = value ? Mathf.Max(2f * capsule.radius, fullHeight * crouchScale) : fullHeight;
        capsule.height = height;
        capsule.center = standingCenter - Vector3.up * ((fullHeight - height) * .5f);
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

