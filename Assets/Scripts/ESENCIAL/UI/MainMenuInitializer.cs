using UnityEngine;

public class MainMenuInitializer : MonoBehaviour
{
    [SerializeField] private PanelManager panelManager;
    [SerializeField] private Panel initialPanel;

    private void Start()
    {
        panelManager.OpenRootPanel(initialPanel);
    }
}
