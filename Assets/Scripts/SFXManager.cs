using UnityEngine;

// basing this script off of this video: https://www.youtube.com/watch?v=DU7cgVsU2rM
public class SFXManager : MonoBehaviour
{
    // singleton wow
    public static SFXManager instance;

    [SerializeField] private AudioSource soundFXObject;

    // more singleton shenanigans
    private void Awake()
    {
        if (instance == null) 
        {
            instance = this;
        }
    }

    // instanitating (playing) a sound 
    public void PlaySFXClip(AudioClip clip, Transform spawnTransform, float volume)
    {
        // new sound
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
        // set its audio to the passed clip
        audioSource.clip = clip;
        // set volume to passed volume        
        audioSource.volume = Mathf.Clamp(volume, 0, 1);
        // play it!
        audioSource.Play();
        // get the length of the clip to destroy it once it has passed
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }
}
