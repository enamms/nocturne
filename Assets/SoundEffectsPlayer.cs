using UnityEngine;

public class SoundEffectsPlayer : MonoBehaviour
{
    public AudioSource src;
    public AudioClip sfx;

    public void WhatHaffenVella()
    {
        src.clip = sfx;
        src.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        src.PlayOneShot(clip);
    }
}
