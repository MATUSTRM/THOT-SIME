
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Disparar : MonoBehaviour
{
    [Header("INPUT SYSTEM")]
    public InputActionReference aimMouse;
    public InputActionReference aimGamepad;

    [Header("DISPARO")]
    public LibreriaDeSonidos sonidosDisparo;
    public GameObject balaPrefab;
    public GameObject muzzleFlash;
    public Transform spawnPoint;
    public Transform pivoteArma;
    public float tiempoCadencia;
    public float fuerzaCadencia;
    //EVENTOS

    public static event Action AlDisparar;

    [Header("APUNTADO")]
    public bool seguirMouse = true;
    public bool seguirAnalogo = true;
    [Range(0.1f, 0.9f)]
    public float zonaMuerta = 0.2f;

    [Header("REFERENCIAS")]
    public float t;
    public Rigidbody2D rb2d;

    bool facingRight = true;
    bool usandoMouse = true;

    Vector2 direccionAnalogo;

    Camera cam;
    [Header("VIBRACION")]
    public ShakeMando shakeMando;
    private void Awake()
    {
        cam = Camera.main;
    }

    private void OnEnable()
    {
        if (aimMouse != null)
        {
            aimMouse.action.performed += OnMouseAim;
            aimMouse.action.Enable();
        }

        if (aimGamepad != null)
        {
            aimGamepad.action.performed += OnGamepadAim;
            aimGamepad.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (aimMouse != null)
        {
            aimMouse.action.performed -= OnMouseAim;
            aimMouse.action.Disable();
        }

        if (aimGamepad != null)
        {
            aimGamepad.action.performed -= OnGamepadAim;
            aimGamepad.action.Disable();
        }
    }

    // DETECTAR APUNTADO CON MOUSE
    void OnMouseAim(InputAction.CallbackContext context)
    {
        if (!seguirMouse) return;

        usandoMouse = true;
    }

    // DETECTAR APUNTADO CON ANALOGO
    void OnGamepadAim(InputAction.CallbackContext context)
    {
        if (!seguirAnalogo) return;

        Vector2 input = context.ReadValue<Vector2>();

        if (input.magnitude < zonaMuerta) return;

        direccionAnalogo = input.normalized;
        usandoMouse = false;
    }

    // DISPARO
    public void Shoot()
    {
        GameObject bala = Instantiate(
            balaPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        if (!facingRight)
            bala.transform.right = -bala.transform.right;

        Instantiate(
            muzzleFlash,
            spawnPoint.position,
            spawnPoint.rotation
        );

        SoundFXManager.instance.ReproducirSFX(sonidosDisparo);
        AlDisparar?.Invoke();
        if (shakeMando != null)
            shakeMando.Vibrar();

        t = 0;
    }

    private void Recoil()
    {
        if (rb2d == null) return;

        rb2d.AddForce(
            -transform.right * fuerzaCadencia,
            ForceMode2D.Impulse
        );
    }

    private void Update()
    {
        t += Time.deltaTime;

        SeguirMouse();
    }

    // APUNTADO
    void SeguirMouse()
    {
        Vector2 direccion;

        if (usandoMouse && seguirMouse)
        {
            if (cam == null) return;

            Vector3 mp = aimMouse.action.ReadValue<Vector2>();

            mp.z = Mathf.Abs(
                cam.transform.position.z - pivoteArma.position.z
            );

            Vector3 wmp = cam.ScreenToWorldPoint(mp);

            direccion = wmp - pivoteArma.position;
        }
        else if (seguirAnalogo)
        {
            direccion = direccionAnalogo;
        }
        else
        {
            return;
        }

        if (direccion.sqrMagnitude < 0.001f) return;

        direccion.Normalize();

        // FLIP DEL PERSONAJE
        if (direccion.x > 0 && !facingRight)
        {
            Flip();
        }
        else if (direccion.x < 0 && facingRight)
        {
            Flip();
        }

        // ROTACION DEL ARMA
        pivoteArma.right = facingRight
            ? direccion
            : -direccion;
    }

    public void Flip()
    {
        Vector3 localScale = transform.localScale;

        localScale.x *= -1;

        facingRight = !facingRight;

        transform.localScale = localScale;
    }
}
