using UnityEngine;

public class ParticleDeath : MonoBehaviour
{

    [SerializeField] private ParticleSystem particle;
    [SerializeField] private HpSystem Hp;
    void OnEnable()
    {
        Debug.Log("ParticleDeath activado");

        if (Hp != null)
        {
            Hp.OnDie += PlayVfxDeath;
            Debug.Log("Suscrito a OnDie");
        }
        else
        {
            Debug.LogError("HpSystem no asignado");
        }
    }

    public void PlayVfxDeath()
    {
        Debug.Log("¡Evento OnDie recibido!");

        if (particle == null)return;
        particle.Play();
        
    }
    void OnDisable()
    {
        if (Hp != null)
        {
            Hp.OnDie -= PlayVfxDeath;
        }
    }
}
