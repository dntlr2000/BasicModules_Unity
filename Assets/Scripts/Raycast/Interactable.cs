using UnityEngine;

public interface IInteractable
{
    //void Interact(GameObject interactor);
    void TryInteract(GameObject interactor, bool isLookEnter);
}


public abstract class Interactable : MonoBehaviour, IInteractable
{
    [Header("상호작용 설정")]
    //[SerializeField] protected string interactionPrompt = "Press E to interact"; //상호작용 프롬프트
    [SerializeField] protected bool isInteractable = true; //상호작용 가능 여부
    [SerializeField, Min(0f)] protected float holdDuration = 2f;
    protected float heldTime = 0f;
    protected bool isHolding = false;

    //상호작용 조건 검사
    protected virtual bool CanInteract(GameObject interactor, bool isLookEnter)
    {
        // 상호작용 가능 여부를 판단하는 로직을 구현
        return true;
    }

    //상호작용 조건 검사 후 실행
    /// <summary>
    /// 상호작용 조건을 작성하는 메서드
    /// </summary>
    /// <param name="interactor">상호작용을 요청한 플레이어</param>
    /// <param name="isLookEnter">새로 감지가 되었는지</param>
    public void TryInteract(GameObject interactor, bool isLookEnter)
    {
        if (!isInteractable || !isActiveAndEnabled) //상호작용 비활성화 시 중단
        {
            isHolding = false;
            return;
        }

        if (CanInteract(interactor, isLookEnter))
        {
            Interact(interactor);
        }
    }

    protected bool ButtonHold(bool isPressed, bool isLookEnter)
    {
        //버튼을 뗄 때
        if (!isPressed)
        {
            isHolding = false;
            heldTime = 0f;
            return false;
        }

        //처음 누를 때(또는 누르고 있는 상태에서 대상이 바뀔 때)
        if (!isHolding || isLookEnter)
        {
            isHolding = true;
            heldTime = 0f;
            return holdDuration <= 0f; //홀드 지속시간이 0초인 경우
        }

        if (heldTime >= holdDuration) return false; //홀드 종료 시 중복 실행 방지
        heldTime += Time.deltaTime;

        return heldTime >= holdDuration;
    }

    public abstract void Interact(GameObject interactor);
}