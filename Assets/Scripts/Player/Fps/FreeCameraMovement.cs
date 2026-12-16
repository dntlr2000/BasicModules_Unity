using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class FreeCameraMovement : PlayerMovement
{
    protected Vector3 front;
    protected Vector3 right;

    protected Vector3 up;

    [SerializeField] protected float dashMultiply = 2f;

    protected override void Update()
    {
    }

    public override void Move()
    {
        if (originTransform == null) return;

        SetMoveDirection();

        Vector3 direction = Vector3.zero;

        //방향 조작
        if (Keyboard.current.wKey.isPressed) direction += front;
        if (Keyboard.current.sKey.isPressed) direction -= front;

        if (Keyboard.current.dKey.isPressed) direction += right;
        if (Keyboard.current.aKey.isPressed) direction -= right;

        if (Keyboard.current.spaceKey.isPressed) direction += up;
        if (Keyboard.current.ctrlKey.isPressed) direction -= up;

        direction.Normalize();
        float currentSpeed = moveSpeed;
        if (Keyboard.current.shiftKey.isPressed) currentSpeed *= dashMultiply;

        Vector3 newPosition = transform.position + direction * currentSpeed * Time.deltaTime; //위치 갱신


        transform.position = restrictPosition(newPosition);
    }

    protected void SetMoveDirection()
    {
        front = originTransform.forward;
        right = originTransform.right;
        up = originTransform.up;

        front.y = 0;
        right.y = 0;
        up.x = 0;
        up.z = 0;

        front.Normalize();
        right.Normalize();
        up.Normalize();
    }
}
