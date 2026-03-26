using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class playGame : MonoBehaviour
{
    public string nextSceneName;

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}
