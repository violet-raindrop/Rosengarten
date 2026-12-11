using UnityEngine;

public enum SoundType { Music, SoundEffect }; // determines type of sound and how it's played, also affects volume

// scriptable object for each sound used in the game

[CreateAssetMenu(fileName = "Sound", menuName = "Scriptable Objects/Sound")]
public class Sound : ScriptableObject
{
    public string soundName; // key
    public AudioClip sfx;
    public SoundType type;
    public bool loop;
    [Range(0f, 1f)]
    public float volume;
}
