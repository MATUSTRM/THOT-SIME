
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using System;
using System.Collections.Generic;

[Serializable]
public class AudioControl
{
    public string audioName;

    [Header("AUDIO MIXER")]
    public string exposedParameter;

    [Header("UI")]
    public Slider volumeSlider;
    public Button increaseVolumeButton;
    public Button decreaseVolumeButton;

    [Header("SONIDO DE AJUSTE")]
    public AudioClip volumeAdjustSound;
}

public class AudioManager : MonoBehaviour
{
    [Header("AUDIO MIXER")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("AUDIO SOURCE UI")]
    [SerializeField] private AudioSource audioSourceUI;

    [Header("CONTROLES DE VOLUMEN")]
    public List<AudioControl> audioControls = new List<AudioControl>();

    private const float MIN_DB = -80f;
    private const float MAX_DB = 0f;

    private void Start()
    {
        foreach (var audioControl in audioControls)
        {
            if (audioControl == null)
                continue;

            if (audioControl.volumeSlider == null)
                continue;

            if (string.IsNullOrEmpty(audioControl.exposedParameter))
                continue;

            // Cargar volumen guardado.
            float savedVolume = PlayerPrefs.GetFloat(
                audioControl.audioName + "_Volume",
                1f
            );

            // Restaurar Slider.
            audioControl.volumeSlider.SetValueWithoutNotify(savedVolume);

            // Aplicar volumen al AudioMixer.
            ChangeVolume(audioControl);

            // Registrar eventos.
            audioControl.volumeSlider.onValueChanged.AddListener(
                delegate { ChangeVolume(audioControl); }
            );

            if (audioControl.increaseVolumeButton != null)
            {
                audioControl.increaseVolumeButton.onClick.AddListener(
                    delegate { IncreaseVolume(audioControl); }
                );
            }

            if (audioControl.decreaseVolumeButton != null)
            {
                audioControl.decreaseVolumeButton.onClick.AddListener(
                    delegate { DecreaseVolume(audioControl); }
                );
            }
        }
    }

    public void ChangeVolume(AudioControl audioControl)
    {
        float volume = audioControl.volumeSlider.value;

        // Convertir volumen lineal a decibelios.
        float volumeDB = LinearToDecibels(volume);

        // Modificar el parámetro expuesto del AudioMixer.
        audioMixer.SetFloat(
            audioControl.exposedParameter,
            volumeDB
        );

        // Guardar preferencia.
        PlayerPrefs.SetFloat(
            audioControl.audioName + "_Volume",
            volume
        );
    }

    private float LinearToDecibels(float volume)
    {
        if (volume <= 0.0001f)
            return MIN_DB;

        return Mathf.Clamp(
            20f * Mathf.Log10(volume),
            MIN_DB,
            MAX_DB
        );
    }

    public void IncreaseVolume(AudioControl audioControl)
    {
        audioControl.volumeSlider.value = Mathf.Min(
            audioControl.volumeSlider.value + 0.1f,
            1f
        );

        PlayAdjustSound(audioControl);
    }

    public void DecreaseVolume(AudioControl audioControl)
    {
        audioControl.volumeSlider.value = Mathf.Max(
            audioControl.volumeSlider.value - 0.1f,
            0f
        );

        PlayAdjustSound(audioControl);
    }

    private void PlayAdjustSound(AudioControl audioControl)
    {
        if (audioSourceUI == null)
            return;

        if (audioControl.volumeAdjustSound == null)
            return;

        audioSourceUI.PlayOneShot(
            audioControl.volumeAdjustSound
        );
    }
}
