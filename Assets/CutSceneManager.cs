using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class CutSceneManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName = "GameScene"; // Set your game scene name

    public void PlayCutscene()
    {
        Debug.Log("PlayCutscene function called!"); // Debug Log
        gameObject.SetActive(true); // Ensure the GameObject is active

        if (videoPlayer == null)
        {
            Debug.LogError("Video Player is not assigned!");
            return;
        }

        videoPlayer.Play();
        videoPlayer.loopPointReached += OnCutsceneEnd; // Detect when video ends
    }

    void OnCutsceneEnd(VideoPlayer vp)
    {
        Debug.Log("Cutscene finished, loading game scene..."); // Debug Log
        SceneManager.LoadScene(nextSceneName);
    }
}
