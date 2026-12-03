using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Plays clips by file name from Assets/Resources/Audio. A clip that isn't there yet is just silent.
// Creates itself when the game starts and survives scene loads.
public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;

    private AudioSource intro;
    private AudioSource music;
    private AudioSource sfx;

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat("MusicVolume", 0.115f);
        set
        {
            PlayerPrefs.SetFloat("MusicVolume", value);
            if (instance != null) instance.intro.volume = instance.music.volume = value;
        }
    }

    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat("SfxVolume", 0.8f);
        set
        {
            PlayerPrefs.SetFloat("SfxVolume", value);
            if (instance != null) instance.sfx.volume = value;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        GameObject go = new GameObject("AudioManager");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AudioManager>();
    }

    public static void Play(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>("Audio/" + clipName);
        if (clip != null && instance != null)
            instance.sfx.PlayOneShot(clip);
    }

    void Awake()
    {
        intro = gameObject.AddComponent<AudioSource>();
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        intro.volume = music.volume = MusicVolume;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.volume = SfxVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Stages share the menu song, without restarting it, unless a music_stage clip is added.
        AudioClip clip = GameStatManager.IsMinigameScene(scene.name) ? Resources.Load<AudioClip>("Audio/music_stage") : null;
        if (clip == null) clip = Resources.Load<AudioClip>("Audio/music_menu");
        if (clip != music.clip)
        {
            PlayMusic(clip);
        }

        StartCoroutine(AddButtonSounds());
    }

    // An optional "<name>_intro" clip plays once first, so the note that carries over the loop isn't heard at the start.
    private void PlayMusic(AudioClip clip)
    {
        intro.Stop();
        music.Stop();
        music.clip = clip;
        if (clip == null) return;

        double start = AudioSettings.dspTime + 0.2; // Time for the streamed loop to get ready.
        intro.clip = Resources.Load<AudioClip>("Audio/" + clip.name + "_intro");
        if (intro.clip != null)
        {
            intro.PlayScheduled(start);
            start += (double)intro.clip.samples / intro.clip.frequency;
        }
        music.PlayScheduled(start);
    }

    // Waits a frame so the pause menu has spawned.
    private IEnumerator AddButtonSounds()
    {
        yield return null;
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            button.onClick.AddListener(() => Play("sfx_click"));
    }
}
