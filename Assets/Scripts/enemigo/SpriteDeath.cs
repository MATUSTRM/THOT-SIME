using System.Collections.Generic;
using UnityEngine;

public class SpriteDeath : MonoBehaviour
{
    [SerializeField] List<SpriteRenderer> sprites;
    [SerializeField] HpSystem hp;

    public void hide_sprite()
    {
        for (int i = 0; i < sprites.Count; i++)
        {
            sprites[i].enabled = false;
        }
    }
    void OnEnable()
    {
        hp.OnDie += hide_sprite;
    }
    void OnDisable()
    {
        hp.OnDie -= hide_sprite;
    }
}
