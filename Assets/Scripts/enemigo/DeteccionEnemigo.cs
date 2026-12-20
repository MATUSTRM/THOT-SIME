
using UnityEngine;

public class DeteccionEnemigo : MonoBehaviour
{
    [Header("DETECCION")]
    public Transform origenRaycast;
    public float distanciaDeteccion = 6f;
    public LayerMask capasDeteccion;

    [Header("REFERENCIAS")]
    public patrullar patrulla;

    private void Update()
    {
        DetectarJugador();
    }

    private void DetectarJugador()
    {
        Vector2 direccion = transform.localScale.x > 0
            ? Vector2.left
            : Vector2.right;

        RaycastHit2D hit = Physics2D.Raycast(
            origenRaycast.position,
            direccion,
            distanciaDeteccion,
            capasDeteccion
        );

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            patrulla.persecution_speed();
        }
        else
        {
            patrulla.no_persecution_speed();
        }

        Debug.DrawRay(
            origenRaycast.position,
            direccion * distanciaDeteccion,
            hit.collider != null && hit.collider.CompareTag("Player")
                ? Color.red
                : Color.green
        );
    }
}
