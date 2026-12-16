using UnityEngine;
using UnityEngine.InputSystem;

public class InterfaceDestorySample : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isInteractable = true;

    // 바라보는 동안 좌클릭 또는 E키를 누르면 자신을 파괴
    public void TryInteract(GameObject interactor, bool isLookEnter)
    {
        if (!isInteractable || !isActiveAndEnabled) return;

        if (Mouse.current?.leftButton.wasPressedThisFrame == true ||
            Keyboard.current?.eKey.wasPressedThisFrame == true)
        {
            Destroy(gameObject);
        }
    }
}
