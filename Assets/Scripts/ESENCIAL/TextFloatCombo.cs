using UnityEngine;

public class TextFloatCombo : MonoBehaviour
{
    [SerializeField] private TextMesh textMesh;
    [SerializeField] private SystemSCORE systemSCORE;
    private void Start()
    {
        textMesh.text = "";
    }

    private void OnEnable()
    {
        if (systemSCORE != null)
        {
            Debug.Log("TextFloatCombo encontró SystemSCORE: "
                + systemSCORE.name);

            systemSCORE.OnComboMade += UpdateTextCombo;
        }
        else
        {
            Debug.LogError("TextFloatCombo NO encontró SystemSCORE. Instance es NULL.");
        }
    }

    private void OnDisable()
    {
        if (systemSCORE != null)
        {
            systemSCORE.OnComboMade -= UpdateTextCombo;
            
        }
    }

    public void UpdateTextCombo(string text, HpSystem enemy)
    {
        if (enemy != GetComponentInParent<HpSystem>())
            return;

        Debug.Log("Combo recibido por: " + enemy.name);

        textMesh.text = text;
    }
}