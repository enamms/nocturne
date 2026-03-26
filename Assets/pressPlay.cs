using UnityEngine;

public class pressPlay : MonoBehaviour
{
    public GameObject tutorialPanel;
    public GameObject title;
    public GameObject playButton;

    public void Tutorial()
    {
        title.SetActive(false);
        playButton.SetActive(false);
        tutorialPanel.SetActive(true);
    }
}
