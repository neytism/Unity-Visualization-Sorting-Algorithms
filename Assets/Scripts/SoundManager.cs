using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    #region Instance

    private static SoundManager _instance;
    public static  SoundManager Instance
    {
        get { return _instance; }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(this);
            CheckAudioSources();
        }
        else
        {
            Destroy(this);
        }
        
       
    }

    #endregion

    public float minPitch;
    public float maxPitch;
    
    public SoundType[] sounds;
    
    //audio source that dont loop
    private AudioSource _soundSfx;
    //audio source that loops
    private GameObject SFX;

    private AudioSource[] _sfxSources;
    private int _nextSourceIndex = 0;

    private void CheckAudioSources()
    {
        int poolSize = 8; 
        _sfxSources = new AudioSource[poolSize];
        SFX = new GameObject("SFX");
        SFX.transform.SetParent(transform);
    
        for (int i = 0; i < poolSize; i++)
        {
            _sfxSources[i] = SFX.AddComponent<AudioSource>();
            _sfxSources[i].loop = false;
            _sfxSources[i].playOnAwake = false;
        }
    }

    public void PlayOneShotPitch(Sounds sound, float pitch)
    {
        AudioClip clip = GetSoundClip(sound);
        if (clip == null)
        {
            Debug.Log("No clip found for sound Type");
            return;
        }
    
        // Get next available source (round-robin)
        AudioSource source = _sfxSources[_nextSourceIndex];
        _nextSourceIndex = (_nextSourceIndex + 1) % _sfxSources.Length;
    
        // Set pitch accurately once per play
        source.pitch = Mathf.Lerp(minPitch, maxPitch, pitch);
        source.PlayOneShot(clip, 1f);
    }


    private AudioClip GetSoundClip(Sounds sound) //for single sound
    {
        SoundType _soundType = Array.Find(sounds, s => s.soundType == sound);
        if (_soundType != null)
        {
            return _soundType.audioClip;
        }

        return null;
    }
    
    
    [Serializable] public class SoundType
    {
        public Sounds soundType;
        public AudioClip audioClip;
    }
    
    public enum Sounds 
    {
        None,
        UIClick
    }
}

