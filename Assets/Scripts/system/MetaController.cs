
using System;
using UnityEngine;

public class MetaController : MonoBehaviour
{

    public static event Action AlLlegarAMeta;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LlegarAMeta();
        }
    }

    public void LlegarAMeta()
    {
        AlLlegarAMeta?.Invoke();
    }
}
