using UnityEngine;

public class ManualZoneDoorController : MonoBehaviour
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

    public SystemZone systemZone;

    [Header("PUERTAS")]
    public Animator puertaEntrada;
    public Animator puertaSalida;

    private void OnEnable()
    {
        systemZone.AlConseguirTodasLasBanderas += EjecutarAccion;
    }

    private void OnDisable()
    {
        systemZone.AlConseguirTodasLasBanderas -= EjecutarAccion;
    }

    private void EjecutarAccion()
    {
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