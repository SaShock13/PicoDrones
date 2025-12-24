using System;
using UnityEngine;

public class SeamlessFX : MonoBehaviour
{
    public AudioClip audioClip;
    private AudioSource audioSource1, audioSource2;
    private bool isCanPlay = false;
    private bool firstSourcePlaying;



    public float Volume
    {
        get 
        {
            if (audioSource1 == null) return 1;
            return audioSource1.volume; 
        }
        set 
        { 
            audioSource1.volume = value; 
            audioSource2.volume = value; 
        }
    }
    private void Awake()
    {
        audioSource1 = gameObject.AddComponent<AudioSource>();
        audioSource2 = gameObject.AddComponent<AudioSource>();
        
    }

    void Start()
    {
        audioSource1.clip = audioClip;
        audioSource2.clip = audioClip;

        audioSource1.loop = false;
        audioSource2.loop = false;
        StartSound();
        
    }

    void SwitchAudioSource()
    {
        if (isCanPlay)
        {
            if (firstSourcePlaying)
            {
                audioSource2.Play();

                //Debug.Log($"audioSource2.Play(); {this}");
                firstSourcePlaying = false;
            }
            else
            {
                //Debug.Log($"audioSource1.Play(); {this}");
                audioSource1.Play();
                firstSourcePlaying = true;
            }

            Invoke("SwitchAudioSource", audioClip.length - 0.1f); 
        }
    }

    public void StartSound()
    {
        isCanPlay = true;
        firstSourcePlaying = true;
        audioSource1.Play();

        Invoke("SwitchAudioSource", audioClip.length - 0.1f);
    }

    public void StopSound()
    {
        isCanPlay = false;
        audioSource1.Stop();
        audioSource2.Stop();
    }

    
}
