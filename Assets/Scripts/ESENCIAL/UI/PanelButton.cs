
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PanelButton : MonoBehaviour
{
    public enum ActionType
    {
        Open,
        Close,
        Toggle,
        CloseAll,
        Back
    }

    [SerializeField] private PanelManager panelManager;
    [SerializeField] private Panel targetPanel;
    [SerializeField] private ActionType action;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Execute);
    }

    private void Execute()
    {
        if (panelManager == null) return;

        switch (action)
        {
            case ActionType.Open:
                panelManager.OpenPanel(targetPanel);
                break;

            case ActionType.Close:
                panelManager.ClosePanel(targetPanel);
                break;

            case ActionType.Toggle:
                panelManager.TogglePanel(targetPanel);
                break;

            case ActionType.CloseAll:
                panelManager.CloseAllPanels();
                break;

            case ActionType.Back:
                panelManager.GoBack();
                break;
        }
    }

    private void OnDestroy()
    {
        GetComponent<Button>().onClick.RemoveListener(Execute);
    }
}
