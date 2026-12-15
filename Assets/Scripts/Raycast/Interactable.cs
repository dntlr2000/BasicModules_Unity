using UnityEngine;

public interface IInteractable
{
    void Interact(GameObject interactor);
}


public abstract class Interactable : MonoBehaviour, IInteractable
{
    [Header("상호작용 설정")]
    //[SerializeField] protected string interactionPrompt = "Press E to interact"; //상호작용 프롬프트
    [SerializeField] protected bool isInteractable = true; //상호작용 가능 여부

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
            return;
        }

        if (CanInteract(interactor, isLookEnter))
        {
            Interact(interactor);
        }
    }

    public abstract void Interact(GameObject interactor);
}