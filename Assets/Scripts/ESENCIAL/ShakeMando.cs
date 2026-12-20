
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShakeMando : MonoBehaviour
{
    [Header("VIBRACION")]
    [Range(0f, 1f)]
    public float intensidadBaja = 0.3f;

    [Range(0f, 1f)]
    public float intensidadAlta = 0.7f;

    public float duracion = 0.15f;

    private Coroutine vibracionActual;

    public void Vibrar()
    {
        if (Gamepad.current == null) return;

        if (vibracionActual != null)
            StopCoroutine(vibracionActual);

        vibracionActual = StartCoroutine(Shake());
    }

    private IEnumerator Shake()
    {
        Gamepad mando = Gamepad.current;

        mando.SetMotorSpeeds(intensidadBaja, intensidadAlta);

        yield return new WaitForSecondsRealtime(duracion);

        if (mando != null)
            mando.SetMotorSpeeds(0f, 0f);

        vibracionActual = null;
    }

    private void OnDisable()
    {
        if (vibracionActual != null)
        {
            StopCoroutine(vibracionActual);
            vibracionActual = null;
        }

        if (Gamepad.current != null)
            Gamepad.current.SetMotorSpeeds(0f, 0f);
    }
}
