using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle fullscreenToggle;

    void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(AudioManager.MusicVolume);
        sfxSlider.SetValueWithoutNotify(AudioManager.SfxVolume);
        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }

    void OnDisable()
    {
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float value) => AudioManager.MusicVolume = value;
    public void SetSfxVolume(float value) => AudioManager.SfxVolume = value;

    // Unity remembers the window mode between launches by itself.
    public void SetFullscreen(bool on) => Screen.fullScreen = on;
}
