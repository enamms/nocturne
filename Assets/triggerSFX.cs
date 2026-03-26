using UnityEngine;
using System.Collections;

public class triggerSFX : MonoBehaviour
{
    public GameObject whatHaffenVella;
    SoundEffectsPlayer soundEffectsPlayer;

    private void Awake()
    {
        soundEffectsPlayer = GameObject.FindWithTag("Audio").GetComponent<SoundEffectsPlayer>();

    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(PlayWhatHaffenVella());
        }
    }

    IEnumerator PlayWhatHaffenVella()
    {
        yield return new WaitForSeconds(0.2f);
        whatHaffenVella.SetActive(true);
        soundEffectsPlayer.PlaySFX(soundEffectsPlayer.sfx);
        StartCoroutine(CloseWhatHaffenVella());
    }

    IEnumerator CloseWhatHaffenVella()
    {
        yield return new WaitForSeconds(1f);
        whatHaffenVella.SetActive(false);
    }
}
