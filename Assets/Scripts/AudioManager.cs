using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

[Serializable]
public class AudioControl
{
    public string audioName;
    public AudioSource audioSource;
    public Slider volumeSlider;
    public Button increaseVolumeButton;
    public Button decreaseVolumeButton;
    public AudioClip volumeAdjustSound;
}

public class AudioManager : MonoBehaviour
{
    public List<AudioControl> audioControls = new List<AudioControl>();

    void Start()
    {
        foreach (var audioControl in audioControls)
        {
            if (audioControl == null) continue;

            if (audioControl.audioSource == null) continue;
            if (audioControl.volumeSlider == null) continue;
            if (audioControl.increaseVolumeButton == null) continue;
            if (audioControl.decreaseVolumeButton == null) continue;

            float savedVolume = PlayerPrefs.GetFloat(
                audioControl.audioName + "_Volume",
                audioControl.audioSource.volume
            );

            audioControl.volumeSlider.value = savedVolume;
            audioControl.audioSource.volume = savedVolume;

            audioControl.volumeSlider.onValueChanged.AddListener(
                delegate { ChangeVolume(audioControl); }
            );

            audioControl.increaseVolumeButton.onClick.AddListener(
                delegate { IncreaseVolume(audioControl); }
            );

            audioControl.decreaseVolumeButton.onClick.AddListener(
                delegate { DecreaseVolume(audioControl); }
            );
        }
    }

    public void ChangeVolume(AudioControl audioControl)
    {
        audioControl.audioSource.volume = audioControl.volumeSlider.value;

        PlayerPrefs.SetFloat(
            audioControl.audioName + "_Volume",
            audioControl.volumeSlider.value
        );
    }

    public void IncreaseVolume(AudioControl audioControl)
    {
        audioControl.volumeSlider.value = Mathf.Min(
            audioControl.volumeSlider.value + 0.1f,
            1.0f
        );

        ChangeVolume(audioControl);

        if (audioControl.volumeAdjustSound != null)
        {
            audioControl.audioSource.PlayOneShot(audioControl.volumeAdjustSound);
        }
    }

    public void DecreaseVolume(AudioControl audioControl)
    {
        audioControl.volumeSlider.value = Mathf.Max(
            audioControl.volumeSlider.value - 0.1f,
            0.0f
        );

        ChangeVolume(audioControl);

        if (audioControl.volumeAdjustSound != null)
        {
            audioControl.audioSource.PlayOneShot(audioControl.volumeAdjustSound);
        }
    }
}