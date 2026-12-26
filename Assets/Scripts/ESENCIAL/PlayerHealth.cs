
using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public VariableInt playerHealth;

    // EVENTOS ESTÁTICOS
    public static event Action AL_PERDER_VIDA;
    public static event Action<Collision2D> FueTocado_Collider;
    public static event Action CERO_VIDAS_Collider;

    public Panel UI_Gameover;

    public AudioClip sfx_game_over;
    public AudioClip splat;

    [SerializeField] private Timer timer;
    [SerializeField] private ChangeCursor cursorManager;
    [SerializeField] private PanelManager panelManager;
    [SerializeField] private CameraShaker cameraShaker;
    [SerializeField] private Muertes_player muertes_Player;

    [SerializeField] private UI_Manager ui_Manager;


    public void ReducirVida()
    {
        playerHealth.valor--;

        if (playerHealth.valor <= 0)
        {
            CERO_VIDAS_Collider?.Invoke();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // COLISION GLOBAL
        FueTocado_Collider?.Invoke(collision);

        if (collision.collider.CompareTag("Enemy"))
        {
            AL_PERDER_VIDA?.Invoke();
            muerto(collision);
        }
    }



    //------------------------------------------------------------
    // FUNCIONES

    public void muerto(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            playerHealth.valor--;

            transform.position = CheckPointSystem.instance.UltimaPos;

            

            if (playerHealth.valor <= 0)
            {
                timer.reanude_time();
                ui_Manager.ActualizarPuntaje();
                timer.PauseTimer();
                cursorManager.On_cursor_texture();
                gameObject.SetActive(false);

                panelManager.CloseAllPanels();
                UI_GAMEOVER();

                muertes_Player.aumentar_muerte();
                cameraShaker.ShakeCamerasStronger();
                SoundFXManager.instance.ReproducirSFX(splat);
                CERO_VIDAS_Collider?.Invoke();
            }
        }
    }

    public void muerto_trigger(Collider2D collision)
    {
        if (collision.CompareTag("Lava"))
        {
            playerHealth.valor--;
            transform.position = CheckPointSystem.instance.UltimaPos;
            SoundFXManager.instance.ReproducirSFX(splat);
            if (playerHealth.valor <= 0)
            {
                CERO_VIDAS_Collider?.Invoke();
            }
        }
    }

    

    public void UI_GAMEOVER()
    {
        UI_Gameover.gameObject.SetActive(true);
    }
}
