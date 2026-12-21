using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Muertes_player : MonoBehaviour
{
    public TextMeshProUGUI T_cant_muertes;
    [SerializeField] PlayerHealth hpSystem;
    public int Muertes_totales;
    // Start is called before the first frame update


    public void aumentar_muerte()
    {
        Muertes_totales++;
    }

    public void t_mostrar_muertes()
    {
        T_cant_muertes.text = Muertes_totales.ToString();
    }

    void OnEnable()
    {
        if (hpSystem == null) return;
        PlayerHealth.AL_PERDER_VIDA += aumentar_muerte;
    }

    void OnDisable()
    {
        if (hpSystem == null) return;
        PlayerHealth.AL_PERDER_VIDA -= aumentar_muerte;
    }
}
