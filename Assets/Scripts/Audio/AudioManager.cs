using System.Collections.Generic;
using UnityEngine;
using static AudioManager;

public class AudioManager : MonoBehaviour
{
    // A Majority of this script was inspired by the audio manager system made by "HaggisBytes" on youtube

    public enum SoundType
    {
        Jump,
        Burn,
        LavaPopping,
        backgroundMusic
        // add more here if needed
    }

    [System.Serializable]
    public class Sound
    {
        public SoundType type;
        public AudioClip clip;

        [Range(0f, 1f)]
        public float volume;

        [HideInInspector]
        public AudioSource source;
    }

    //Singleton
    public static AudioManager instance;

    // all sounds - set these up in the inspector window
    public Sound[] allSounds;
    private AudioSource _musicSource;

    //runtime collections
    private Dictionary<SoundType, Sound> _soundDictionary = new Dictionary<SoundType, Sound>();

    private void Awake()
    {
        instance = this;

        foreach (var s in allSounds)
        {
            _soundDictionary[s.type] = s;
        }
    }

    public SoundType SelectedSound;

    public void Play(SoundType sound)
    {
        // check sound dictionary for sound of requested type
        if (!_soundDictionary.TryGetValue(sound, out Sound s))
        {
            //sound not found
            Debug.Log($"Sound type {sound} not found");
            return;
        }

        // creating a new sound object
        var soundObj = new GameObject($"Sound_{sound}");
        var audioSource = soundObj.AddComponent<AudioSource>();

        // assigning sound properties

        audioSource.clip = s.clip;
        audioSource.volume = s.volume;

        // play the sound
        audioSource.Play();

        //destroy clip when sound completed
        Destroy(soundObj, s.clip.length);
    }

    public void playBackgroundMusic(SoundType sound)
    {
        // check sound dictionary for sound of requested type
        if (!_soundDictionary.TryGetValue(sound, out Sound track))
        {
            //sound not found
            Debug.Log($"Sound type {sound} not found");
            return;
        }

        if (_musicSource == null)
        {
            var container = new GameObject("SoundTrackObject");
            _musicSource = container.AddComponent<AudioSource>();
            _musicSource.loop = true;
        }
        _musicSource.clip = track.clip;
        _musicSource.volume = track.volume;
        _musicSource.Play();
    }
}
