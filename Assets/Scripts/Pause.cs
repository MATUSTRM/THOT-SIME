
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    
    [Header("Input")]
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private InputActionReference backAction;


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

        if (backAction != null && backAction.action != null)
        {
            backAction.action.performed += OnBack;
            backAction.action.Enable();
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

        if (backAction != null && backAction.action != null)
        {
            backAction.action.performed -= OnBack;
            backAction.action.Disable();
        }
    }
    
    private void OnBack(InputAction.CallbackContext context)
    {
        if (!estaPausado || panelManager == null)
            return;

        if (panelManager.CanGoBack)
        {
            panelManager.GoBack();
        }
        else
        {
            Reanudar();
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
            Volver();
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

    public void Volver()
    {
        if (estaPausado && panelManager != null && panelManager.CanGoBack)
        {
            panelManager.GoBack();
        }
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
