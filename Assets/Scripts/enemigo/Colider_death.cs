using System.Collections.Generic;
using UnityEngine;

public class Colider_death : MonoBehaviour
{
    [SerializeField ]List <Collider2D> coliders;
    [SerializeField ]HpSystem hp;


    void OnEnable()
    {
        hp.OnDie +=OffColider;
    }


    void OnDisable()
    {
        hp.OnDie -= OffColider;
    }

    public void OffColider()
    {
        for (int i = 0; i < coliders.Count; i++)
        {
            coliders[i].enabled = false;
        }
    }


}
