
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHoverImage : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    ISelectHandler,
    IDeselectHandler
{
    [Header("Imagen")]
    [SerializeField] private Image imagen;

    private void Start()
    {
        imagen.enabled = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        MostrarImagen();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OcultarImagen();
    }

    public void OnSelect(BaseEventData eventData)
    {
        MostrarImagen();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        OcultarImagen();
    }

    private void MostrarImagen()
    {
        imagen.enabled = true;
    }

    private void OcultarImagen()
    {
        imagen.enabled = false;
    }
}
