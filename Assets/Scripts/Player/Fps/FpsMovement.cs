using System;
using Unity.U2D.Physics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FpsMovement : PlayerMovement
{
    protected Vector3 front;
    protected Vector3 right;

    [SerializeField] protected float dashMultiply = 2f;
    [SerializeField] protected float acceleration = 20f;

    [SerializeField] protected float JumpHeight = 1.5f;
    [SerializeField] protected LayerMask groundMask;
    [SerializeField] protected Collider collider;

    protected bool jumpRequested = false;

    protected Vector3 targetVelocity;

    protected override void Awake()
    {
        base.Awake();
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (originTransform == null) originTransform = GetComponent<Transform>();
        if (collider == null) collider = GetComponent<Collider>();
    }

    protected override void Update()
    {
        
    }

    public override void Move()
    {
        //if (originTransform == null) return;

        targetVelocity = Vector3.zero;
        Keyboard keyboard = Keyboard.current;
        
        SetMoveDirection();

        Vector3 direction = Vector3.zero;

        //방향 조작
        if (keyboard.wKey.isPressed) direction += front;
        if (keyboard.sKey.isPressed) direction -= front;

        if (keyboard.dKey.isPressed) direction += right;
        if (keyboard.aKey.isPressed) direction -= right;

        if (keyboard.spaceKey.wasPressedThisFrame == true) jumpRequested = true;


        direction.Normalize();
        float currentSpeed = moveSpeed;

        if (Keyboard.current.shiftKey.isPressed) currentSpeed *= dashMultiply;

        targetVelocity = direction * currentSpeed; //위치 갱신

    }

    //물리 로직에 의한 보정
    public override void FixedMove()
    {
        //수평 속도
        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;

        //목표 속도와 현재 속도 차이 계산
        Vector3 velocityChange = targetVelocity - horizontalVelocity;

        //물리 연산에서 가능한 속도 제한
        velocityChange = Vector3.ClampMagnitude(velocityChange, acceleration * Time.fixedDeltaTime);

        rb.AddForce(velocityChange, ForceMode.VelocityChange);

        if (jumpRequested)
        {
            jumpRequested = false;
            Jump();
        }
    }

    protected void SetMoveDirection()
    {
        front = originTransform.forward;
        right = originTransform.right;

        front.y = 0;
        right.y = 0;

        front.Normalize();
        right.Normalize();
    }

    public override void Jump()
    {
        if (rb == null) return;

        if (rb.linearVelocity.y > 0.1f || !CheckGrounded()) return;

        float jumpSpeed = Mathf.Sqrt(-2f * Physics.gravity.y * JumpHeight);

        //현재 수직 속도를 고려하여 필요한 속도 변화량 계산
        float velocityChange = jumpSpeed - rb.linearVelocity.y;
        rb.AddForce(Vector3.up * velocityChange, ForceMode.VelocityChange);
    }

    //땅 감지
    protected bool CheckGrounded()
    {
        if (collider == null) return false;
        Bounds bounds = collider.bounds;

        return Physics.Raycast(bounds.center, Vector3.down, bounds.extents.y + 0.05f, groundMask, QueryTriggerInteraction.Ignore);
    }
}
