using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class nextCutScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(NextScene());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator NextScene()
    {
        yield return new WaitForSeconds(6.8f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
