using System;
using System.Linq;
using UnityEngine;
using Random = System.Random;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] AudioSource source;
    [SerializeField] private AudioClip[] clips;
 
    public static Action<string> OnAudioCallEvent;

    public void Awake()
    {
        if(instance != null && instance != this)
            {
            Destroy(this.gameObject);
            return;
            }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void OnEnable()
    {
        OnAudioCallEvent += PlayAudio;
    }

    private void PlayAudio(string obj)
    {        
        AudioClip targetClip = clips.FirstOrDefault(clip => clip.name == obj);

        if (targetClip != null)
        {
            source.PlayOneShot(targetClip);
        }
    }

    private void OnDisable()
    {
        OnAudioCallEvent -= PlayAudio;
    }
}