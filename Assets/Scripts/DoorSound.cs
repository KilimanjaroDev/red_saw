using UnityEngine;


public class DoorSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip handleClip; // звук ручки
    public AudioClip slamClip;   // звук хлопання дверей


    public void PlayHandleSound()
    {
        audioSource.PlayOneShot(handleClip);
    }


    public void PlaySlamSound()
    {
        audioSource.PlayOneShot(slamClip);
    }
}



