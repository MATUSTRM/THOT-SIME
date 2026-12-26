using System;
using UnityEngine;

public class MetaController : MonoBehaviour
{
    public static event Action OnMeta;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LlegarAMeta();
        }
    }

    public void LlegarAMeta()
    {
        OnMeta?.Invoke();
    }
}
