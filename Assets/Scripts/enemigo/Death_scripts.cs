using System.Collections.Generic;
using UnityEngine;

public class Death_scripts : MonoBehaviour
{
    [SerializeField] List<MonoBehaviour> monoBehaviours;
    [SerializeField] HpSystem hp;



    public void inactive_scripts()
    {
        if (monoBehaviours == null)
        return;
        for (int i = 0; i < monoBehaviours.Count; i++)
        {
            monoBehaviours[i].enabled = false;
        }
    }

    void OnEnable()
    {
        hp.OnDie += inactive_scripts;
    }
    void OnDisable()
    {
        hp.OnDie -= inactive_scripts;
    }
}
