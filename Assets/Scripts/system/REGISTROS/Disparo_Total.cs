using UnityEngine;
using TMPro;
public class Disparo_Total : MonoBehaviour
{
    public int contadorDisparos = 0;
    public TextMeshProUGUI t_total_disparos;
    void OnEnable()
    {
        Disparar.AlDisparar += ContarDisparo;
    }

    void OnDisable()
    {
        Disparar.AlDisparar -= ContarDisparo;
    }
    public void ContarDisparo()
    {
        contadorDisparos++;
        
    }

    public void T_disparo_total()
    {
        t_total_disparos.text = contadorDisparos.ToString();
    }
}
