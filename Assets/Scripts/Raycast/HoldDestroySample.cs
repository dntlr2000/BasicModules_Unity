using UnityEngine;
using UnityEngine.InputSystem;

public class HoldDestroySample : Interactable
{
    protected override bool CanInteract(GameObject interactor, bool isLookEnter)
    {
        bool isPressed = Keyboard.current.eKey.isPressed == true;
        return ButtonHold(isPressed, isLookEnter);
    }

    public override void Interact(GameObject interactor)
    {
        Destroy(gameObject);
    }

}
