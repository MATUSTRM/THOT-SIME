using UnityEngine;

public class PuertaPrevia : MonoBehaviour
{
    public SystemZone systemZone;
    public Animator animator;

    private void OnEnable()
    {
        systemZone.AlConseguirTodasLasBanderas += AbrirPuerta;
    }

    private void OnDisable()
    {
        systemZone.AlConseguirTodasLasBanderas -= AbrirPuerta;
    }

    private void AbrirPuerta()
    {
        animator.SetTrigger("open");
    }
}