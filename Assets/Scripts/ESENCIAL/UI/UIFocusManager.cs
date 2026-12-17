
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class UIFocusManager : MonoBehaviour
{
    public void SetFocus(Selectable button)
    {
        if (button == null || !button.IsInteractable())
            return;

        StartCoroutine(ApplyFocus(button));
    }

    private IEnumerator ApplyFocus(Selectable button)
    {
        yield return null;

        if (button == null || !button.isActiveAndEnabled || !button.IsInteractable())
            yield break;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    public void SetDefaultFocus(Selectable button)
    {
        SetFocus(button);
    }

    public void ClearFocus()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }
}
