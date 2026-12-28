using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    [Header("參考")]
    [SerializeField] private Transform seat;

    [Header("物理")]
    [SerializeField] private float motorTorque = 900f;
    [SerializeField] private float brakeTorque = 1200f;
    [SerializeField] private float steerAngle = 28f;

    [SerializeField] private WheelCollider[] driveWheels;
    [SerializeField] private WheelCollider[] steerWheels;

    public bool IsOccupied { get; private set; }
    public Vector3 SeatPosition => seat != null ? seat.position : transform.position;

    public bool TrySetOccupied(bool occupied)
    {
        IsOccupied = occupied;
        if (occupied)
            GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
        return true;
    }

    public void SetOccupied(bool occupied) => IsOccupied = occupied;

    private void FixedUpdate()
    {
        if (!IsOccupied) return;

        float throttle = Input.GetAxis("Vertical");
        float steer = Input.GetAxis("Horizontal");

        foreach (var wheel in driveWheels)
        {
            wheel.motorTorque = throttle * motorTorque;
            wheel.brakeTorque = Mathf.Abs(throttle) < 0.05f ? brakeTorque * 0.05f : 0f;
        }
        foreach (var wheel in steerWheels)
            wheel.steerAngle = steer * steerAngle;

        if (Input.GetKey(KeyCode.Space))
            foreach (var wheel in driveWheels)
                wheel.brakeTorque = brakeTorque;
    }
}
