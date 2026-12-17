
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHoverImage : MonoBehaviour,
    ISelectHandler,
    IDeselectHandler
{
    [Header("Imagen")]
    [SerializeField] private Image imagen;

    private void Awake()
    {
        if (imagen != null)
            imagen.enabled = false;
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (imagen != null)
            imagen.enabled = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (imagen != null)
            imagen.enabled = false;
    }
}
