using System;
using UnityEngine;

public class SystemZone : MonoBehaviour
{
    public Bandera[] banderas;

    public int cantidadBanderasRequeridas = 3;

    [SerializeField] private int banderasRecolectadas = 0;

    // EVENTOS
    public event Action AlConseguirTodasLasBanderas;

    private void OnEnable()
    {
        foreach (Bandera bandera in banderas)
        {
            bandera.OnRecolectar += RecolectarBandera;
        }
    }

    private void OnDisable()
    {
        foreach (Bandera bandera in banderas)
        {
            bandera.OnRecolectar -= RecolectarBandera;
        }
    }

    private void RecolectarBandera()
    {
        banderasRecolectadas++;
        ActualizarEstadoBanderas();
    }

    private void ActualizarEstadoBanderas()
    {
        if (banderasRecolectadas >= cantidadBanderasRequeridas)
        {
            AlConseguirTodasLasBanderas?.Invoke();
        }
    }

    public void ResetearBanderas()
    {
        foreach (Bandera bandera in banderas)
        {
            bandera.recolectada = false;
        }

        banderasRecolectadas = 0;
    }
}