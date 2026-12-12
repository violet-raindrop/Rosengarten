using TMPro;
using UnityEditor.Timeline;
using UnityEngine;

public abstract class InitializeScene : MonoBehaviour
{
    public string musicName = "Roses Idling";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeLevel();
        if (SFXManager.musicIsPlaying()) SFXManager.stopMusic();
        SFXManager.Play(musicName, transform);
        Destroy(gameObject);
    }

    public abstract void InitializeLevel();
}
