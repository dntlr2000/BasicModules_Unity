using UnityEngine;
using UnityEngine.InputSystem;

public abstract class ControllableCamera : BasicCamera
{

    //x,y,z축 회전
    protected float xRotation; //pitch
    protected float yRotation; //yaw
    protected float zRotation; //roll

    [Header("Camera Settings")]
    [SerializeField] protected float sensitivity = 1f;
    [SerializeField] protected float keySensivity = 100f;
    [SerializeField] protected float minPitch = -85f;
    [SerializeField] protected float maxPitch = 85f;

    protected InputAction InputAction;
    //Input은 구버전 Input System을 사용하고 있으므로, 새로운 Input System을 사용하려면 InputAction을 사용해야 함

    protected override void Start()
    {
        base.Start();

        InputAction = InputSystem.actions.FindAction("Player/Look", true);

        //xRotation = transform.eulerAngles.x;
        xRotation = Mathf.DeltaAngle(0f, transform.eulerAngles.x); //x축 회전값을 -180~180 범위로 변환
        //yRotation = transform.eulerAngles.y;
        yRotation = Mathf.DeltaAngle(0f, transform.eulerAngles.y); //y축 회전값을 -180~180 범위로 변환
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();
    }

    protected virtual void RotateCamera(float _sensitivity) //실제 회전 적용
    {
        Vector2 lookInput = InputAction.ReadValue<Vector2>();
        //마우스 입력을 기반으로 카메라 회전 계산
        yRotation += lookInput.x * _sensitivity;
        //yRotation += Input.GetAxis("Mouse Y") * _sensitivity;
        xRotation -= lookInput.y * _sensitivity;
        //xRotation += Input.GetAxis("Mouse X") * _sensitivity;

        //x축 회전 제한
        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        //회전 적용
        QuaternionRotation = Quaternion.Euler(xRotation, yRotation, zRotation);
    }

    protected virtual void ControlCamera() //조작 후 회전 모듈 호출
    {
        float tempSensitivy;

        if (InputAction.activeControl?.device is Pointer) //Pointer => 마우스, 터치스크린, 터치펜 등
        {
            tempSensitivy = sensitivity;
        }
        else //키보드, 조이스틱 등
        {
            tempSensitivy = sensitivity * Time.deltaTime * keySensivity; //조이스틱의 경우 민감도를 높임
        }

        RotateCamera(tempSensitivy);
    }

    protected abstract Vector3 CalculateOffset(); //카메라 위치 계산 => ThirdPersonCamera, FirstPersonCamera에서 구현

    protected override void ChaseTarget()
    {
        if (pivot == null || !followTarget) return;

        ControlCamera();
        SetLocation(CalculateOffset());
        base.ChaseTarget();
    }

}
