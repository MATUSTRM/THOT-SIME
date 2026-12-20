
using UnityEngine;

public class EnemyDetection2D : MonoBehaviour
{
    public Color gizmoColor = Color.yellow;

    [Range(0.1f, 50f)]
    public float detectionRadius = 5f;

    public LayerMask targetLayer;
    public Transform player;

    public bool isPlayerBehind = false;

    private Vector2 enemyForward;

    private void Update()
    {
        if (player == null)
            return;

        // Dirección hacia donde mira el enemigo.
        // Tu sprite mira originalmente hacia la izquierda.
        enemyForward = transform.localScale.x > 0
            ? Vector2.left
            : Vector2.right;

        // Comprobar si el jugador está detrás.
        Vector2 directionToPlayer =
            (player.position - transform.position).normalized;

        isPlayerBehind = Vector2.Dot(directionToPlayer, enemyForward) < 0;

        // Si está detrás, no lanzar el Raycast.
        if (isPlayerBehind)
            return;

        // Detectar al jugador mediante Raycast.
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            enemyForward,
            detectionRadius,
            targetLayer
        );

        if (hit.collider != null && hit.collider.transform == player)
        {
            Debug.Log("JUGADOR DETECTADO");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = gizmoColor;

        Vector2 direction = transform.localScale.x > 0
            ? Vector2.left
            : Vector2.right;

        Gizmos.DrawRay(
            transform.position,
            direction * detectionRadius
        );
    }
}
