using UnityEngine;

public class FirstPersonCamera : ControllableCamera
{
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

    protected override Vector3 CalculateOffset()
    {
        return Vector3.zero; //1인칭 카메라는 피벗과 동일한 위치에 위치해야 함
    }
}
