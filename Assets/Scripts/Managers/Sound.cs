using UnityEngine;

/// <summary>Plays the clips in Resources/Audio. Replace a file there to change a sound.</summary>
public class Sound : MonoBehaviour
{
    private const string MutedKey = "muted";

    private static Sound instance;

    private AudioSource effects;

    public static bool Muted
    {
        get => PlayerPrefs.GetInt(MutedKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(MutedKey, value ? 1 : 0);
            AudioListener.volume = value ? 0f : 1f;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        var host = new GameObject("Sound");
        DontDestroyOnLoad(host);
        instance = host.AddComponent<Sound>();
        instance.effects = host.AddComponent<AudioSource>();

        var music = host.AddComponent<AudioSource>();
        music.clip = Resources.Load<AudioClip>("Audio/music");
        music.loop = true;
        music.volume = 0.3f;
        music.Play();

        AudioListener.volume = Muted ? 0f : 1f;
    }

    public static void Play(string clip)
    {
        if (instance != null) { instance.effects.PlayOneShot(Resources.Load<AudioClip>("Audio/" + clip), 0.7f); }
    }
}
