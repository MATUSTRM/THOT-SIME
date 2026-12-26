using System;
using UnityEngine;

public class Bandera : MonoBehaviour
{
    public bool recolectada = false;
    Animator anim;

    [Header("SONIDO")]
    public AudioClip sonidoRecoleccion;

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

            SoundFXManager.instance.ReproducirSFX(sonidoRecoleccion);

            OnRecolectar?.Invoke();
        }
    }
}