
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RayDirection : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public Transform pivoteArma;
    public Disparar disparo;

    [Header("LONGITUD")]
    public float longitudLinea = 5f;

    [Header("APARIENCIA")]
    public float grosorInicial = 0.08f;
    public float grosorFinal = 0.01f;

    public Color colorInicial = Color.red;
    public Color colorFinal = new Color(1f, 0f, 0f, 0f);

    [Header("EFECTOS")]
    public bool pulsacion = true;
    public float velocidadPulso = 4f;
    public float intensidadPulso = 0.025f;

    private LineRenderer linea;

    private void Awake()
    {
        linea = GetComponent<LineRenderer>();

        linea.positionCount = 2;
        linea.useWorldSpace = true;

        linea.numCapVertices = 5;
        linea.numCornerVertices = 5;

        Gradient gradiente = new Gradient();

        gradiente.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(colorInicial, 0f),
                new GradientColorKey(colorFinal, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        linea.colorGradient = gradiente;

        linea.widthCurve = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(1f, 0f)
        );
    }

    private void Update()
    {
        if (pivoteArma == null || disparo == null) return;

        Vector2 direccion = disparo.transform.localScale.x > 0
            ? pivoteArma.right
            : -pivoteArma.right;

        Vector3 inicio = pivoteArma.position;
        Vector3 final = inicio + (Vector3)(direccion.normalized * longitudLinea);

        linea.SetPosition(0, inicio);
        linea.SetPosition(1, final);

        float pulso = pulsacion
            ? Mathf.Sin(Time.time * velocidadPulso) * intensidadPulso
            : 0f;

        linea.startWidth = grosorInicial + pulso;
        linea.endWidth = grosorFinal;
    }
}
