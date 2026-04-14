using UnityEngine;

public class LightSwitchSound : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Цей метод викликається з Animation Event
    public void PlaySwitchSound()
    {
        if (audioSource != null)
        {
            audioSource.Play(); // відтворює AudioClip, який ти підв’язав у Inspector
        }
    }
}
