
using UnityEngine;
using UnityEngine.InputSystem;

public class DeviceDetector : MonoBehaviour
{
    private void OnEnable()
    {
        InputSystem.onActionChange += OnActionChange;
    }

    private void OnDisable()
    {
        InputSystem.onActionChange -= OnActionChange;
    }

    private void OnActionChange(object action, InputActionChange change)
    {
        if (change != InputActionChange.ActionPerformed)
            return;

        InputDevice device = null;

        if (action is InputAction inputAction)
        {
            device = inputAction.activeControl?.device;
        }

        if (device == null)
            return;

        if (device is Gamepad)
        {
            SetCursor(false);
        }
        else if (device is Keyboard || device is Mouse)
        {
            SetCursor(true);
        }
    }

    private void SetCursor(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = CursorLockMode.None;
    }
}
