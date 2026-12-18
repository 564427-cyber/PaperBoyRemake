using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public enum SoundType
    {
        Crash,
        Brake,
        Throw,
        Engine,
        DogBark,
        DoorBell,
        Glass
        // Add more sound types as needed
    }

    [System.Serializable]
    public class Sound
    {
        public SoundType Type;
        public AudioClip Clip;
        [Range(0f, 1f)]
        public float Volume = 1f;
        [HideInInspector]
        public AudioSource Source;
    }

    //Singleton
    public static AudioManager Instance;
    //All sounds and their associated type - Set these in the inspector
    public Sound[] AllSounds;
    //Runtime collections
    private Dictionary<SoundType, Sound> soundDictionary = new Dictionary<SoundType, Sound>();
    private AudioSource musicSource;

    private void Awake()
    {
        //Assign singleton
        Instance = this;
        //Set up sounds
        foreach (var s in AllSounds)
        {
            soundDictionary[s.Type] = s;
        }
    }
    //Call this method to play a sound
    public void Play(SoundType type)
    {
        //Make sure there's a sound assigned to your specified type
        if (!soundDictionary.TryGetValue(type, out Sound s))
        {
            Debug.LogWarning($"Sound type {type} not found!");
            return;
        }
        Debug.Log($"Play {type} at {Time.time}", this);
        //Creates a new sound object
        var soundObj = new GameObject($"Sound_{type}");
        var audioSrc = soundObj.AddComponent<AudioSource>();
        //Assigns your sound properties
        audioSrc.clip = s.Clip;
        audioSrc.volume = s.Volume;
        //Play the sound
        audioSrc.Play();
        //Destroy the object
        Destroy(soundObj, s.Clip.length);
    }
    //Call this method to change music tracks
    public void ChangeMusic(SoundType type)
    {
        if (!soundDictionary.TryGetValue(type, out Sound track))
        {
            Debug.LogWarning($"Music track {type} not found!");
            return;
        }
        if (musicSource == null)
        {
            var container = new GameObject("SoundTrackObj");
            musicSource = container.AddComponent<AudioSource>();
            musicSource.loop = true;
        }
        musicSource.clip = track.Clip;
        musicSource.Play();
    }
}