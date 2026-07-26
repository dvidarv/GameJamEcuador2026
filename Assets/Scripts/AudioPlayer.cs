using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip splatterClip;

    public void PlayHurtAudio()
    {
        audioSource.PlayOneShot(hurtClip);
    }

    public void PlaySplatterAudio()
    {
        audioSource.PlayOneShot(splatterClip);
    }
}
