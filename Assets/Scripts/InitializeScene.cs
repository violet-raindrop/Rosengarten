using TMPro;
using UnityEditor.Timeline;
using UnityEngine;

public abstract class InitializeScene : MonoBehaviour
{
    // music, default is open world music
    public string musicName = "Roses Idling";

    // does these functions and immediately kills this object
    void Start()
    {
        InitializeLevel(); // abstract class
        if (SFXManager.musicIsPlaying()) SFXManager.stopMusic();
        SFXManager.Play(musicName, transform);
        Destroy(gameObject);
    }

    // calls level function that can be specialized for the level
    public abstract void InitializeLevel();
}
