using System;
using UnityEngine;

public class HpSystem : MonoBehaviour, Damagable
{
    public int hp;
    public bool destruirAlMorir;

    public event Action OnHit;
    public event Action OnDie;

    public static event Action<HpSystem> OnAnyDie;

    public void TakeDamage(int damage)
    {
        if (hp <= 0) return;

        hp -= damage;
        CheckHP();
    }

    private void CheckHP()
    {
        if (hp > 0)
            OnHit?.Invoke();
        else
            Die();
    }

    private void Die()
    {
        OnDie?.Invoke();
        OnAnyDie?.Invoke(this);

        if (destruirAlMorir)
            Destroy(transform.parent.gameObject);
    }
}