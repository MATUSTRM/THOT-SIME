
using UnityEngine;
using UnityEngine.UI;

public class Panel : MonoBehaviour
{
    [Header("UI Focus")]
    [SerializeField] private Button defaultButton;
    [SerializeField] private UIFocusManager focusManager;

    private void OnEnable()
    {
        if (focusManager != null)
            focusManager.SetDefaultFocus(defaultButton);
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public bool IsOpen()
    {
        return gameObject.activeSelf;
    }

    public Button GetDefaultButton()
    {
        return defaultButton;
    }
}
