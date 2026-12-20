using UnityEngine;

public class EnemySoundDeath : MonoBehaviour
{
    public LibreriaDeSonidos sonidos;
    [SerializeField] HpSystem hp;
    [SerializeField] AudioSource audioSource;
    

    public void play_sound_death()
    {
        audioSource.PlayOneShot(sonidos.clip);
    }

    void OnEnable()
    {
        hp.OnDie += play_sound_death;
    }
    void OnDisable()
    {
        hp.OnDie -= play_sound_death;
    }
}
