
using UnityEngine;
using UnityEngine.UI;

public class Panel : MonoBehaviour
{
    [Header("UI Focus")]
    [SerializeField] private Selectable defaultButton;


    private void OnEnable()
    {
        if (defaultButton != null)
            defaultButton.Select();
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

    public Selectable GetDefaultButton()
    {
        return defaultButton;
    }
}
