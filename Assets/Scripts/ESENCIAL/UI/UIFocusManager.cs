
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class UIFocusManager : MonoBehaviour
{
    public void SetFocus(Button button)
    {
        if (button == null || !button.gameObject.activeInHierarchy)
            return;

        if (!button.interactable)
            return;

        StartCoroutine(ApplyFocus(button));
    }

    private IEnumerator ApplyFocus(Button button)
    {
        yield return null;

        if (button == null || !button.gameObject.activeInHierarchy || !button.interactable)
            yield break;

        EventSystem es = EventSystem.current;

        if (es == null)
            yield break;

        es.SetSelectedGameObject(null);
        es.SetSelectedGameObject(button.gameObject);
    }

    public void SetDefaultFocus(Button button)
    {
        SetFocus(button);
    }

    public void ClearFocus()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }
}
