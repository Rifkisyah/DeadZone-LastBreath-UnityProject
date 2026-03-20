using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle bgmToggle;
    [SerializeField] private Toggle sfxToggle;

    [Header("Audio Source")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clip")]
    [SerializeField] private AudioClip[] bgmClips;
    [SerializeField] private AudioClip uiClickClip;

    private bool isBGMMuted;
    private bool isSFXMuted;

    private const string KEY_BGM = "BGM";
    private const string KEY_SFX = "SFX";
    private const string KEY_BGM_MUTE = "BGM_MUTE";
    private const string KEY_SFX_MUTE = "SFX_MUTE";

    private void Start()
    {
        LoadSettings();
        InitUI();
        ApplyAllAudio();

        PlayBGM(0);
    }

    private void LoadSettings()
    {
        isBGMMuted = PlayerPrefs.GetInt(KEY_BGM_MUTE, 0) == 1;
        isSFXMuted = PlayerPrefs.GetInt(KEY_SFX_MUTE, 0) == 1;
    }

    private void InitUI()
    {
        float bgm = PlayerPrefs.GetFloat(KEY_BGM, 1f);
        float sfx = PlayerPrefs.GetFloat(KEY_SFX, 1f);

        if (bgmSlider != null)
        {
            bgmSlider.value = bgm;
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = sfx;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (bgmToggle != null)
            bgmToggle.isOn = !isBGMMuted;

        if (sfxToggle != null)
            sfxToggle.isOn = !isSFXMuted;
    }

    // ================= BGM =================

    public void PlayBGM(int index)
    {
        if (bgmSource == null || bgmClips.Length == 0) return;
        if (index < 0 || index >= bgmClips.Length) return;

        bgmSource.clip = bgmClips[index];
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void SetBGMVolume(float value)
    {
        PlayerPrefs.SetFloat(KEY_BGM, value);
        ApplyBGM();
    }

    public void OnBGMChanged(bool isOn)
    {
        isBGMMuted = !isOn;
        PlayerPrefs.SetInt(KEY_BGM_MUTE, isBGMMuted ? 1 : 0);
        ApplyBGM();
    }

    private void ApplyBGM()
    {
        if (bgmSource == null) return;

        float volume = PlayerPrefs.GetFloat(KEY_BGM, 1f);
        bgmSource.volume = isBGMMuted ? 0f : volume;
    }

    // ================= SFX =================

    public void PlayUISound()
    {
        if (sfxSource == null || uiClickClip == null) return;
        if (isSFXMuted) return;

        float volume = PlayerPrefs.GetFloat(KEY_SFX, 1f);
        sfxSource.PlayOneShot(uiClickClip, volume);
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat(KEY_SFX, value);
        ApplySFX();
    }

    public void OnSFXChanged(bool isOn)
    {
        isSFXMuted = !isOn;
        PlayerPrefs.SetInt(KEY_SFX_MUTE, isSFXMuted ? 1 : 0);
        ApplySFX();
    }

    private void ApplySFX()
    {
        if (sfxSource == null) return;

        float volume = PlayerPrefs.GetFloat(KEY_SFX, 1f);
        sfxSource.volume = isSFXMuted ? 0f : volume;
    }

    private void ApplyAllAudio()
    {
        ApplyBGM();
        ApplySFX();
    }
}