using UnityEngine;

[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(-50)]
public sealed class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] Rigidbody player;
    [SerializeField] float distance = 4.1f;
    [SerializeField] float shoulder = 0.47f;
    [SerializeField] float focusHeight = 0.38f;
    [SerializeField] float pitch = 14f;
    [SerializeField] float sensitivity = 3f;
    [SerializeField] LayerMask obstacles = Physics.DefaultRaycastLayers;

    PlayerMovement movement;
    float yaw, reach, height;
    readonly RaycastHit[] hits = new RaycastHit[32];
    public Quaternion Heading => Quaternion.Euler(0, yaw, 0);

    public void Setup(Rigidbody target)
    {
        player = target;
        movement = target.GetComponent<PlayerMovement>();
        // Sentinel faces local -Z.
        yaw = player.rotation.eulerAngles.y + 180f;
        height = player.transform.TransformPoint(Vector3.up * focusHeight).y;
        reach = distance;
        PlaceCamera(1f);
    }

    void Awake() => Setup(player);

    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxisRaw("Mouse X") * sensitivity;
            pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * sensitivity, -20f, 65f);
        }
        distance = Mathf.Clamp(distance - Input.mouseScrollDelta.y * .35f, 2.4f, 7f);
    }

    void FixedUpdate()
    {
        player.MoveRotation(Heading * Quaternion.Euler(0, 180f, 0));
    }

    void LateUpdate() => PlaceCamera(1f - Mathf.Exp(-14f * Time.deltaTime));

    void PlaceCamera(float blend)
    {
        Vector3 pivot = player.transform.TransformPoint(Vector3.up * focusHeight);
        if (movement != null) pivot.y -= movement.CameraDrop;
        height = Mathf.Lerp(height, pivot.y, blend);
        pivot.y = height;
        var rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rotation * new Vector3(shoulder, 0, -distance);
        float limit = offset.magnitude;
        Vector3 axis = offset.normalized;
        int count = Physics.SphereCastNonAlloc(pivot, .18f, axis, hits, limit, obstacles, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
            if (hits[i].rigidbody != player)
                limit = Mathf.Min(limit, Mathf.Max(.02f, hits[i].distance - .04f));
        reach = Mathf.Min(limit, Mathf.Lerp(reach, limit, blend));
        transform.SetPositionAndRotation(pivot + axis * reach, rotation);
    }
}
