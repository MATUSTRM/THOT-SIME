using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Proyectil : MonoBehaviour
{
    public LayerMask capasImpacto;
    public int damage;
    public GameObject impactPrefab;
    public float velocidadBala;
    RaycastHit2D hit;
    public Rigidbody2D rb2d;

    Vector3 posicionAnterior;
    SonidosGameObject sonidosGO;

    private void Awake()
    {
        sonidosGO = GetComponent<SonidosGameObject>();
    }

    IEnumerator Start()
    {
        posicionAnterior = transform.position;
        yield return new WaitForSeconds(3);

        Destroy(gameObject);
    }

    private void Update()
    {
        Vector2 posicionActual = transform.position;
        Vector2 direccion = posicionActual - (Vector2)posicionAnterior;

        if (direccion.sqrMagnitude > 0.0001f)
        {
            hit = Physics2D.Raycast(
                posicionAnterior,
                direccion.normalized,
                direccion.magnitude,
                capasImpacto
            );

            if (hit.collider != null)
            {
                Damagable objetivo = hit.transform.GetComponent<Damagable>();

                if (objetivo != null)
                    objetivo.TakeDamage(damage);

                if (impactPrefab)
                    Instantiate(impactPrefab, hit.point, Quaternion.identity);

                if (sonidosGO != null)
                    sonidosGO.ReproducirSonido();

                Destroy(gameObject);
                return;
            }
        }

        posicionAnterior = posicionActual;
    }

    private void FixedUpdate()
    {
        rb2d.linearVelocity = transform.right * velocidadBala;
    }




}
