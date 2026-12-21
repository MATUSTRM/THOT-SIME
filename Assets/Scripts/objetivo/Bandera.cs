
using System;
using UnityEngine;

public class Bandera : MonoBehaviour
{
    public bool recolectada = false;
    Animator anim;

    // EVENTO
    public event Action OnRecolectar;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !recolectada)
        {
            recolectada = true;
            anim.Play("checkpointPaso");

            OnRecolectar?.Invoke();
        }
    }
}
