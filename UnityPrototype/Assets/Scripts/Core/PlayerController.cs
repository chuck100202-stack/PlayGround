using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public enum MotionMode { Walking, Driving }
    [Header("移動")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float gravity = -20f;

    [Header("手感")]
    [SerializeField] private float rotationSpeed = 12f;

    public MotionMode Mode { get; private set; } = MotionMode.Walking;
    private CharacterController characterController;
    private VehicleController activeVehicle;
    private Vector3 velocity;

    private void Awake() => characterController = GetComponent<CharacterController>();

    private void Update()
    {
        if (Mode == MotionMode.Walking)
            UpdateWalking();
        else
            SyncWithVehicle();

        if (Input.GetKeyDown(KeyCode.E))
            TryToggleVehicle();
    }

    private void UpdateWalking()
    {
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector3 move = (Camera.main.transform.right * input.x + Camera.main.transform.forward * input.y).normalized;
        move.y = 0f;

        if (input.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        characterController.Move(move * speed * Time.deltaTime);

        if (characterController.isGrounded && velocity.y < 0f) velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    private void TryToggleVehicle()
    {
        if (Mode == MotionMode.Driving)
        {
            activeVehicle.SetOccupied(false);
            activeVehicle = null;
            Mode = MotionMode.Walking;
            characterController.enabled = true;
            return;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, 2.5f);
        foreach (var hit in hits)
        {
            var vehicle = hit.GetComponentInParent<VehicleController>();
            if (vehicle == null || !vehicle.TrySetOccupied(true)) continue;

            activeVehicle = vehicle;
            Mode = MotionMode.Driving;
            characterController.enabled = false;
            return;
        }
    }

    private void SyncWithVehicle()
    {
        if (activeVehicle != null)
            transform.SetPositionAndRotation(activeVehicle.SeatPosition, activeVehicle.transform.rotation);
    }
}
