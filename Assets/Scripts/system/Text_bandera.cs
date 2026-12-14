
using UnityEngine;

public class Text_bandera : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private TextMesh texto_mesh;

    [Header("Configuracion")]
    [SerializeField] private string mensaje = "";

    private void Awake()
    {
        // Buscar el TextMesh si no fue asignado
        if (texto_mesh == null)
        {
            texto_mesh = GetComponentInChildren<TextMesh>();
        }
    }

    private void Start()
    {
        cambiar_Texto(mensaje);
    }

    public void cambiar_Texto(string texto)
    {
        if (texto_mesh == null)
        {
            Debug.LogError(
                "Text_bandera: No se encontro TextMesh en " + gameObject.name,
                this
            );

            return;
        }

        texto_mesh.text = texto ?? "";
    }

    public void destruir()
    {
        Destroy(gameObject);
    }
}
