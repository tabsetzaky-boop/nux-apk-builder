using UnityEngine;

public class CarController : MonoBehaviour {
    [SerializeField] private WheelCollider fl, fr, bl, br;
    [SerializeField] private Transform flT, frT, blT, brT;
    public float motorForce = 1500f, steerAngle = 30f, brakeForce = 3000f;
    private float horizontalInput, verticalInput;
    private bool isBraking;

    void FixedUpdate() {
        GetInput();
        HandleMotor();
        HandleSteering();
        UpdateWheels();
    }

    void GetInput() {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        isBraking = Input.GetKey(KeyCode.Space);
    }

    void HandleMotor() {
        bl.motorTorque = verticalInput * motorForce;
        br.motorTorque = verticalInput * motorForce;
        float currentBrake = isBraking ? brakeForce : 0f;
        ApplyBraking(currentBrake);
    }

    void ApplyBraking(float force) {
        fl.brakeTorque = fr.brakeTorque = bl.brakeTorque = br.brakeTorque = force;
    }

    void HandleSteering() {
        fl.steerAngle = fr.steerAngle = horizontalInput * steerAngle;
    }

    void UpdateWheels() {
        UpdateWheelPos(fl, flT); UpdateWheelPos(fr, frT);
        UpdateWheelPos(bl, blT); UpdateWheelPos(br, brT);
    }

    void UpdateWheelPos(WheelCollider col, Transform trans) {
        Vector3 pos; Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        trans.position = pos; trans.rotation = rot;
    }
}