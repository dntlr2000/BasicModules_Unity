using UnityEngine;
//using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [Header("상호작용 설정")]

    [SerializeField] protected Camera playerCamera;
    [SerializeField] protected LayerMask interactableLayer = Physics.DefaultRaycastLayers; //상호작용 가능한 레이어
    [SerializeField] protected float interactionRange = 3f; //상호작용 범위
    [SerializeField] protected Transform interactionOrigin; //상호작용 거리와 장애물 유무를 판단하는 기준점(거리 보정)

    //[Header("플레이어 상태")] //플레이어 상태 등 상세 조건은 하위 클래스에서 구현 예정
    //[SerializeField] protected State state; /
    //protected InputAction interactAction;
    protected IInteractable previousTarget; //이전까지 바라보던 대상

    //protected IInteractable currentTarget;

    protected virtual void Awake()
    {
        //interactAction = InputSystem.actions.FindAction("Player/Interact", true);

        if (interactionOrigin == null)
        {
            interactionOrigin = transform;
        }
        //if (state == null)
        //{
        //    state = GetComponent<State>();
        //}
    }


    protected virtual void LateUpdate()
    {
        //if (state != null && !state.CheckCanAct())
        //{
            //previousTarget = null; 플레이어가 행동 불가능할 경우 감지 상태 초기화
            //return;
        //}

        IInteractable currentTarget = DetectTarget();

        //이전 대상과 다르면 새로 바라본 것으로 간주
        bool isLookEnter = currentTarget != null && currentTarget != previousTarget;

        previousTarget = currentTarget;

        if (currentTarget == null) return;

        //bool isPressed = interactAction.WasPressedThisFrame();

        currentTarget.TryInteract(gameObject, isLookEnter);

        /*
        if (interactAction.triggered)
        {
            TryInteract();
        }
        */

    }

    //상호작용 대상 탐색 후 반환
    protected virtual IInteractable DetectTarget()
    {
        if (playerCamera == null) return null;
        // 화면 중앙으로부터 Ray 발사
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        // 카메라와 플레이어 사이의 거리까지 탐색 범위에 포함
        float cameraDistance = Vector3.Distance(ray.origin, interactionOrigin.position);

        // 상호작용 최종 범위
        float rayDistance = interactionRange + cameraDistance;

        // Ray에 가장 먼저 충돌한 대상 탐색
        if (!Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableLayer, QueryTriggerInteraction.Ignore))
        {
            return null;
        }

        // 충돌한 대상이 Interactable를 상속 받고있는지 확인
        IInteractable target = hit.collider.GetComponent<IInteractable>();


        if (target == null)
        {
            return null;
        }

        float distance = Vector3.Distance(interactionOrigin.position, hit.point);

        if (distance > interactionRange) //상호작용 범위를 벗어난 경우
        {
            return null;
        }

        // 3인칭에서는 카메라에서 대상이 보이더라도 플레이어와 대상 상에 벽이 존재 가능 => 벽 통과
        if (Physics.Linecast(interactionOrigin.position, hit.point, out RaycastHit obstacle, interactableLayer, QueryTriggerInteraction.Ignore))
        {
            if (obstacle.collider.GetComponent<IInteractable>() != target) //상호작용 대상과 플레이어 사이에 장애물이 있는 경우
            {
                return null;
            }
        }

        return target;
    }



    //상호작용 시도 // 과거 구현 시도 잔재지만 일단 남겨놓음
    /*
    protected virtual void TryInteract()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("[PlayerInteractor] Player camera is not assigned.");
            return;
        }
        // 화면 중앙으로부터 Ray 발사
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        // 카메라와 플레이어 사이의 거리까지 탐색 범위에 포함
        float cameraDistance = Vector3.Distance(ray.origin, interactionOrigin.position);

        // 상호작용 최종 범위
        float rayDistance = interactionRange + cameraDistance;

        // Ray에 가장 먼저 충돌한 대상 탐색
        if (!Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableLayer, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        // 충돌한 대상이 IInteractable 인터페이스를 구현하고 있는지 확인
        IInteractable target = hit.collider.GetComponent<IInteractable>();


        if (target == null)
        {
            return;
        }

        float distance = Vector3.Distance(interactionOrigin.position, hit.point);

        if (distance > interactionRange) //상호작용 범위를 벗어난 경우
        {
            return;
        }

        // 3인칭에서는 카메라에서 대상이 보이더라도 플렝어와 대상 상에 벽이 존재 가능 => 벽 통과
        if (Physics.Linecast(interactionOrigin.position, hit.point, out RaycastHit obstacle, interactableLayer, QueryTriggerInteraction.Ignore))
        {
            if (obstacle.collider.GetComponent<IInteractable>() == null) //상호작용 대상과 플레이어 사이에 장애물이 있는 경우
            {
                return;
            }

        }
        target.Interact(gameObject);
    }
    */
}

