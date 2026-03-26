using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroVideoPlayer : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName = "TitleScreen"; // Change to your title scene name

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd; // Subscribe to event
        videoPlayer.Play(); // Start playing
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextSceneName); // Load title screen when video ends
    }
}
