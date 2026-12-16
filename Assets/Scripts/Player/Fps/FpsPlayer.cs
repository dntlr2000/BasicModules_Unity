using System;
using UnityEngine;

public class FpsPlayer : Player3D
{
    [SerializeField] ControllableCamera Camera;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        movement.Move();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (movement == null || !movement.isActiveAndEnabled) return;

        if (!state.CheckCanAct()) return;
        movement.FixedMove();
    }
}
