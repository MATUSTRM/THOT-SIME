
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIFocusManager : MonoBehaviour
{
    [Header("Focus")]
    [SerializeField] private Selectable defaultButton;


    
    public void SetFocus(Selectable button)
    {
        if (button == null || !button.IsInteractable())
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    public void SetDefaultFocus()
    {
        SetFocus(defaultButton);
    }

    public void ClearFocus()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }
}
