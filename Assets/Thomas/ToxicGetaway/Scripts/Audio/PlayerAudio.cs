using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAudio : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip playerJumpSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            PlayJumpSound();
        }
    }

    public void PlayJumpSound()
    {
        if (playerJumpSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(playerJumpSound);
        }
    }
}
