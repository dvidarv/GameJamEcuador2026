using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip music;

    public void PlayMusic()
    {
        audioSource.clip = music;
        audioSource.loop = true;
        audioSource.Play();
    }
}
