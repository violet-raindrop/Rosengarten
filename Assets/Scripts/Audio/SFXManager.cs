using UnityEngine;
using System.Collections;
using System.Collections.Generic;


// basing this script off of the one made in class and this video: https://www.youtube.com/watch?v=DU7cgVsU2rM
public class SFXManager : MonoBehaviour
{
    // singleton wow
    public static SFXManager instance;

    // volume sliders
    [Range(0f, 1f)]
    public float masterVolume;
    [Range(0f, 1f)]
    public float musicVolume;
    [Range(0f, 1f)]
    public float sfxVolume;

    // sound source obj
    [SerializeField] private AudioSource soundFXObject;

    // list of all available sounds (scripted objects)
    public List<Sound> sounds;

    // more singleton shenanigans
    private void Awake()
    {
        // die if already exists, otherwise audio manager is this
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // updating volume and checking if music has played every frame
    private void Update()
    {
        if (PlayerPrefs.HasKey("masterVolume"))
            masterVolume = PlayerPrefs.GetInt("masterVolume") / 100;
        if (PlayerPrefs.HasKey("musicVolume"))
            musicVolume = (PlayerPrefs.GetInt("musicVolume") * masterVolume) / 100;
        if (PlayerPrefs.HasKey("SFXVolume"))
            sfxVolume = (PlayerPrefs.GetInt("SFXVolume") * masterVolume) / 100;
    }

    // instanitating (playing) a sound via a passed string
    static public void Play(string soundName, Transform spawnTransform)
    {
        // if playing sound without a manager, make new one
        if (instance == null)
            instance = new SFXManager();

        // searching for sound by the passed key (string)
        Sound sound = null;

        // searching for sound
        foreach (Sound s in instance.sounds)
        {
            if (s.soundName == soundName)
            {
                sound = s;
                break;
            }
        }

        // NOT FOUND
        if (sound == null)
        {
            Debug.Log("failed to play sound: invalid name");
            return;
        }
        else
            Play(sound, spawnTransform); // play sound via scriptable object
    }

    // actual play sound method
    static public void Play(Sound sound, Transform spawnTransform)
    {
        // if playing sound without a manager, make new one
        if (instance == null)
            instance = new SFXManager();

        // new sound
        AudioSource audioSource = Instantiate(instance.soundFXObject, spawnTransform.position, Quaternion.identity, instance.transform);

        // null sound
        if (sound == null)
        {
            Debug.Log("failed to play sound: invalid name");
            return;
        }

        // set its audio to the passed clip via the scripted object
        audioSource.clip = sound.sfx;

        // set volume with sound's volume and volume sliders
        if (sound.type == SoundType.Music)
            audioSource.volume = Mathf.Clamp(sound.volume, 0, instance.musicVolume) * instance.masterVolume;
        else
            audioSource.volume = Mathf.Clamp(sound.volume, 0, instance.sfxVolume) * instance.masterVolume;

        // play it!
        audioSource.Play();
        audioSource.loop = sound.loop;

        // get the length of the clip to destroy it once it has passed if doesnt loop
        if (!sound.loop)
        {
            float clipLength = audioSource.clip.length;
            Destroy(audioSource.gameObject, clipLength);
        } 
    }

    // checking if music is playing
    // returns true if so
    static public bool musicIsPlaying ()
    {
        if (instance != null)
            foreach (Transform child in instance.transform)
            {
                AudioSource sound = child.GetComponent<AudioSource>();

                if (sound.isPlaying && sound.loop) return true;
            }
        return false;
    }

    // stop all looping sounds (including music)
    static public void stopMusic()
    {
        foreach (Transform child in instance.transform)
        {
            AudioSource sound = child.GetComponent<AudioSource>();

            if (sound.loop) Destroy(child.gameObject);
        }
    }

    // stop every sound
    static public void stopAllSounds()
    {
        foreach (Transform child in instance.transform)
            Destroy(child.gameObject);
    }
}
