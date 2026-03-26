using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;
    private AudioSource audioSource;

    [Header("Music Tracks")]
    public AudioClip titleMusic;
    public AudioClip levelMusic;
    public AudioClip cutsceneMusic;
    public AudioClip bossMusic;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Keep it alive between scenes
            audioSource = GetComponent<AudioSource>();
            audioSource.loop = true;

            SceneManager.sceneLoaded += OnSceneLoaded; // Listen for scene changes

            PlayMusicForScene(SceneManager.GetActiveScene().name); // Play initial music
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    void PlayMusicForScene(string sceneName)
    {
        AudioClip clipToPlay = null;

        if (sceneName == "TitleScreen")
            clipToPlay = titleMusic;
        else if (sceneName.StartsWith("SampleScene")) // Example: Level1, Level2, etc.
            clipToPlay = levelMusic;
        else if (sceneName.StartsWith("PlayerCutScene")) // Example: Cutscene1, Cutscene2, etc.
            clipToPlay = cutsceneMusic;
        else if (sceneName == "BossLevel")
            clipToPlay = bossMusic;

        if (clipToPlay != null && audioSource.clip != clipToPlay)
        {
            audioSource.clip = clipToPlay;
            audioSource.Play();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // Unsubscribe when destroyed
    }
}
