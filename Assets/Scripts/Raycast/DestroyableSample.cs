using UnityEngine;
using UnityEngine.InputSystem;

public class DestroyableSample : Interactable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // 구버전의 키 입력 시스템 (Input Manager)은 범용 모듈에서는 사용하지 않음 => Input System Packagr를 사용을 권장함
    protected override bool CanInteract(GameObject interactor, bool isLookEnter)
    {
        bool InteractKeyPressed = false;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            InteractKeyPressed = true;

        if (Keyboard.current != null && Keyboard.current[Key.E].wasPressedThisFrame)
            InteractKeyPressed = true;

        return InteractKeyPressed;
    }

    public override void Interact(GameObject interactor)
    {
        Destroy(this.gameObject);
    }
}
