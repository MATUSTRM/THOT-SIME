
using UnityEngine;

public class ZoneDoorController : MonoBehaviour
{
    public enum TipoPuerta
    {
        Entrada,
        Salida,
        Ambas
    }

    [Header("CONFIGURACION")]
    public TipoPuerta tipoPuerta;
    public bool abrirPuerta = false;
    [Header("PUERTAS")]
    public Animator puertaEntrada;
    public Animator puertaSalida;

    private bool triggerEjecutado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (triggerEjecutado) return;

        triggerEjecutado = true;

        if (abrirPuerta)
        {
            AbrirPuertas();
        }
        else
        {
            CerrarPuertas();
        }
    }

    public void CerrarPuertas()
    {
        switch (tipoPuerta)
        {
            case TipoPuerta.Entrada:
                puertaEntrada.SetTrigger("close");
                break;

            case TipoPuerta.Salida:
                puertaSalida.SetTrigger("close");
                break;

            case TipoPuerta.Ambas:
                puertaEntrada.SetTrigger("close");
                puertaSalida.SetTrigger("close");
                break;
        }
    }

    public void AbrirPuertas()
    {
        switch (tipoPuerta)
        {
            case TipoPuerta.Entrada:
                puertaEntrada.SetTrigger("open");
                break;

            case TipoPuerta.Salida:
                puertaSalida.SetTrigger("open");
                break;

            case TipoPuerta.Ambas:
                puertaEntrada.SetTrigger("open");
                puertaSalida.SetTrigger("open");
                break;
        }
    }
}
