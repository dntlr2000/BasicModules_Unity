using System;
using UnityEngine;

public class ThirdPersonCamera : ControllableCamera
{
    [Header("3인칭 카메라 설정")]
    [SerializeField] private float distanceMultiply = 5f; //카메라와 피벗 사이 거리 배율

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void LateUpdate()
    {
        base.LateUpdate();
    }

    protected override Vector3 CalculateOffset() //카메라 위치 계산
    {
        Vector3 offset = Vector3.back * distanceMultiply; //카메라 위치 계산

        return QuaternionRotation * offset; //회전 적용
    }
}
