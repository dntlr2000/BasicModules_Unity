using UnityEngine;

public class BasicCamera : MonoBehaviour
{

    [Header("스크립트 추적")]
    [SerializeField] protected Transform pivot;
    [SerializeField] protected bool followTarget = true; //스크립트에 의해 target를 따라가게 할지 여부
    [SerializeField] protected Vector3 ChaseLocation = Vector3.zero;
    [SerializeField] protected Quaternion QuaternionRotation = Quaternion.identity;

    protected virtual void Start()
    {
        
    }

    // Update is called once per frame
    protected virtual void LateUpdate()
    {
        ChaseTarget(); 
    }

    public virtual void ChangeTarget(Transform newTarget) //피벗 변경
    {
        pivot = newTarget;
    }

    protected virtual void ChaseTarget() //피벗으로부터 정해진 거리, 방향으로 카메라 위치를 이동시키고 회전 적용 (1회)
    { //Update(LateUpdate)에서 호출하면 매 프레임마다 피벗을 따라가게 됨
        if (pivot != null && followTarget)
        {
            transform.position = pivot.transform.position + ChaseLocation;
            transform.rotation = QuaternionRotation;
        }
    }

    protected void SetToTarget() //카메라가 피벗을 향하게 함
    {
        if (pivot != null)
        {
            Vector3 direction = pivot.transform.position - transform.position;
            QuaternionRotation = Quaternion.LookRotation(direction, Vector3.up);
        }
    }

    protected void SetLocation(Vector3 newLocation) //피벗으로부터 방향 및 거리 조정
    {
        ChaseLocation = newLocation;
    }

    protected void ChangeFollowState(bool newState) //카메라가 스크립트로 피벗을 따라가게 할지 여부
    {
        followTarget = newState;
    }

    protected void LockCursor(bool lockCursor) //커서 잠금
    {
        Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockCursor;
    }
}
