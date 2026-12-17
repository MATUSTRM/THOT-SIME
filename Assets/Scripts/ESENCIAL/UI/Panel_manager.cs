
using System.Collections.Generic;
using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private List<Panel> panels = new List<Panel>();

    private List<Panel> navigationHistory = new List<Panel>();

    public bool CanGoBack => navigationHistory.Count > 1;

    public Panel CurrentPanel
    {
        get
        {
            if (navigationHistory.Count == 0)
                return null;

            return navigationHistory[navigationHistory.Count - 1];
        }
    }

    // Abre el panel inicial y limpia el historial.
    public void OpenRootPanel(Panel panel)
    {
        if (panel == null) return;

        CloseAllPanels();

        navigationHistory.Clear();
        navigationHistory.Add(panel);

        panel.Open();
    }

    // Abre un panel y lo agrega al historial.
    public void OpenPanel(Panel panel)
    {
        if (panel == null) return;

        // Si ya estamos en ese panel, no hacemos nada.
        if (CurrentPanel == panel) return;

        // Si el panel ya estaba en el historial,
        // volvemos a él en lugar de duplicarlo.
        int index = navigationHistory.IndexOf(panel);

        if (index >= 0)
        {
            while (navigationHistory.Count > index + 1)
            {
                Panel current = CurrentPanel;
                current.Close();
                navigationHistory.RemoveAt(
                    navigationHistory.Count - 1
                );
            }

            panel.Open();
            return;
        }

        if (CurrentPanel != null)
            CurrentPanel.Close();

        navigationHistory.Add(panel);
        panel.Open();
    }

    // Retrocede al panel anterior.
    public void GoBack()
    {
        if (!CanGoBack) return;

        CurrentPanel.Close();

        navigationHistory.RemoveAt(
            navigationHistory.Count - 1
        );

        CurrentPanel.Open();
    }

    public void ClosePanel(Panel panel)
    {
        if (panel == null) return;

        int index = navigationHistory.IndexOf(panel);

        if (index == navigationHistory.Count - 1 && CanGoBack)
        {
            GoBack();
            return;
        }

        panel.Close();

        if (index >= 0)
            navigationHistory.RemoveAt(index);
    }

    public void CloseAllPanels()
    {
        foreach (Panel panel in panels)
        {
            if (panel != null)
                panel.Close();
        }

        navigationHistory.Clear();
    }

    public void TogglePanel(Panel panel)
    {
        if (panel == null) return;

        if (panel.IsOpen())
            ClosePanel(panel);
        else
            OpenPanel(panel);
    }
}
