
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ControlesPlayer : MonoBehaviour
{
    // INPUT SYSTEM
    [Header("Input Actions")]
    public InputActionReference movimientoAction;
    public InputActionReference saltoAction;
    public InputActionReference disparoAction;
    
    [Header("Movimiento Suavizado")]
    public float aceleracion = 20f;
    public float desaceleracion = 25f;
    float velocidadActual;

    // PUBLIC  
    public bool puedeDisparar, puedeMoverse, puedeSaltar;
    public bool isOnPlatform;
    public Rigidbody2D platformRB;
        
    public LayerMask layerPiso;

    public DatosSalto datosSalto;
    public Animator anim;

    public float velocidadMovimiento;
    public AudioClip sonidoSalto, sonidoAterrizaje;
    public LibreriaDeSonidos sonidosPasos;

    public float tiempoEntrePasos;
    public UnityEvent onShootUnity;
    public UnityEvent onJumpUnity;

    // EVENTOS ESTATICOS

    public static event Action onJump;

    // PRIVATE
    Rigidbody2D rb2d;
    Disparar disparar;

    float horizontal;
    float gravedad;
    float tiempoUltimoPaso;

    bool grounded;
    bool checkCayendo;
    bool saltando;

    PrevenirDispararPiso prevenirDispararPiso;

    // SINGLETON
    private static ControlesPlayer _instance;

    public static ControlesPlayer Instance
    {
        get { return _instance; }
    }

    private void Awake()
    {
        _instance = this;

        rb2d = GetComponent<Rigidbody2D>();
        disparar = GetComponent<Disparar>();

        gravedad = Physics2D.gravity.y;

        prevenirDispararPiso =
            GetComponentInChildren<PrevenirDispararPiso>();

        CheckPointSystem.instance.ActualizarUltimaPos(
            transform.position
        );
    }

    private void OnEnable()
    {
        movimientoAction?.action.Enable();
        saltoAction?.action.Enable();
        disparoAction?.action.Enable();
        MetaController.AlLlegarAMeta += desactivar_controles;
    }

    private void OnDisable()
    {
        movimientoAction?.action.Disable();
        saltoAction?.action.Disable();
        disparoAction?.action.Disable();
        MetaController.AlLlegarAMeta -= desactivar_controles;
    }

    private void Update()
    {
        Saltar();
        Moverse();
        Disparar();
        DatosAnimator();
    }

    // INPUT
    public bool GetShootInput()
    {
        return disparoAction != null &&
               disparoAction.action.IsPressed();
    }

    // ANIMATOR
    void DatosAnimator()
    {
        anim.SetBool("ground", grounded);

        anim.SetFloat(
            "velocidadX",
            (rb2d.linearVelocity.x != 0 && horizontal != 0) ? 1 : 0
        );
    }

    // SALTO
    void Saltar()
    {
        if (!puedeSaltar) return;

        bool saltoPresionado = saltoAction != null &&
                               saltoAction.action.WasPressedThisFrame();

        bool mantenerSalto = saltoAction != null &&
                             saltoAction.action.IsPressed();

        if (grounded && saltoPresionado)
        {
            rb2d.linearVelocity = new Vector2(
                rb2d.linearVelocity.x,
                datosSalto.velocidadSalto
            );

            SoundFXManager.instance.ReproducirSFX(sonidoSalto);

            saltando = true;

            if (!checkCayendo)
            {
                checkCayendo = true;
                StartCoroutine(CheckAterrizaje());
            }

            onJumpUnity?.Invoke();
            onJump?.Invoke();
        }

        // CAIDA RAPIDA
        if (rb2d.linearVelocity.y < 0)
        {
            rb2d.linearVelocity += new Vector2(
                0,
                gravedad * (datosSalto.multiplicadorCaida - 1)
                * Time.deltaTime
            );
        }
        // SALTO VARIABLE
        else if (rb2d.linearVelocity.y > 0 && !mantenerSalto)
        {
            rb2d.linearVelocity += new Vector2(
                0,
                gravedad * (datosSalto.multiplicadorSaltoBajo - 1)
                * Time.deltaTime
            );
        }
    }

    // DISPARO
    void Disparar()
    {
        if (!puedeDisparar) return;

        bool disparoPresionado = disparoAction != null &&
                                 disparoAction.action.WasPressedThisFrame();

        if (disparoPresionado &&
            disparar.t > disparar.tiempoCadencia &&
            !prevenirDispararPiso.ArmaEnPiso)
        {
            disparar.Shoot();

            anim.Play(AnimacionesPlayer.disparar, 1, 0);

            rb2d.AddForce(
                -transform.right * 10,
                ForceMode2D.Impulse
            );

            
            
        }
    }

    // MOVIMIENTO
    void Moverse()
    {
        Vector2 movimiento = movimientoAction.action.ReadValue<Vector2>();

        float objetivo = puedeMoverse
            ? movimiento.x * velocidadMovimiento
            : 0f;

        float velocidadCambio = Mathf.Abs(objetivo) > 0.01f
            ? aceleracion
            : desaceleracion;

        velocidadActual = Mathf.MoveTowards(
            velocidadActual,
            objetivo,
            velocidadCambio * Time.deltaTime
        );

        horizontal = velocidadActual;

        SonidosPaso();
    }

    private void FixedUpdate()
    {
        rb2d.linearVelocity = new Vector2(
            horizontal,
            rb2d.linearVelocity.y
        );
    }

    // SONIDOS DE PASOS
    void SonidosPaso()
    {
        if (Time.time > tiempoUltimoPaso + tiempoEntrePasos &&
            horizontal != 0 &&
            grounded)
        {
            SoundFXManager.instance.ReproducirSFX(sonidosPasos);
            tiempoUltimoPaso = Time.time;
        }
    }

    // METODOS PUBLICOS
    public void HaySuelo(bool state)
    {
        grounded = state;
    }

    public void activar_Salto()
    {
        puedeSaltar = true;
    }
    public void desactivar_controles()
    {
        desactivar_disparo();
        desactivar_mover();
        desactivar_salto();  
    }
    public void desactivar_salto()
    {
        puedeSaltar = false;
    }

    public void activar_disparo()
    {
        puedeDisparar = true;
    }

    public void desactivar_disparo()
    {
        puedeDisparar = false;
    }

    public void activar_moverse()
    {
        puedeMoverse = true;
    }

    public void desactivar_mover()
    {
        puedeMoverse = false;
        horizontal = 0;
    }

    public void Detener()
    {
        horizontal = 0f;
    }

    // CHECK ATERRIZAJE
    IEnumerator CheckAterrizaje()
    {
        yield return new WaitForSeconds(0.1f);

        while (!grounded)
        {
            yield return null;
        }

        SoundFXManager.instance.ReproducirSFX(sonidoAterrizaje);

        anim.Play(AnimacionesPlayer.aterrizar);

        saltando = false;
        checkCayendo = false;
    }
}
