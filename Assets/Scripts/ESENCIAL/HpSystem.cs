using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using Unity.VisualScripting;

public class HpSystem : MonoBehaviour, Damagable
{
    public int hp;
    
    public UnityEvent onHit, onMuere;
    public bool destruirAlMorir;

    public static event Action ondie;
    public void TakeDamage(int damage)
    {
        hp -= damage;
        CheckHP();
    }

    void CheckHP()
    {
        if (hp > 0)
            Hit();
        else
            Muere();
    }

    void Hit()
    {
        onHit.Invoke();
    }
    void Muere()
    {
        onMuere?.Invoke();
        ondie?.Invoke();
        if (destruirAlMorir) Destroy(gameObject);
    }


}
