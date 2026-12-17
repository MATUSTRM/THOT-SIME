
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference pauseAction;

    [Header("Panels")]
    [SerializeField] private PanelManager panelManager;
    [SerializeField] private Panel menuPausa;

    [Header("Events")]
    public UnityEvent Esta_pausado;
    public UnityEvent Esta_reanudado;

    private bool estaPausado = false;

    private void OnEnable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.performed += OnPause;
            pauseAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.performed -= OnPause;
            pauseAction.action.Disable();
        }

        if (estaPausado)
        {
            Time.timeScale = 1f;
            estaPausado = false;
        }
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        if (!estaPausado)
        {
            Pausar();
        }
        else if (panelManager != null && panelManager.CanGoBack)
        {
            panelManager.GoBack();
        }
    }

    private void Pausar()
    {
        if (menuPausa == null || panelManager == null)
            return;

        Time.timeScale = 0f;
        estaPausado = true;

        panelManager.OpenRootPanel(menuPausa);

        Esta_pausado?.Invoke();
    }

    public void Reanudar()
    {
        if (!estaPausado) return;

        panelManager.CloseAllPanels();

        Time.timeScale = 1f;
        estaPausado = false;

        Esta_reanudado?.Invoke();
    }

    public void ReiniciarJuego()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
