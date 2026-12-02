using UnityEngine;

public class Beeping : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip beep;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

        void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }
    

    // Update is called once per frame
    void Update()
    {
      PlayBeepSound();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("car"))
        {
            PlayBeepSound();
        }
    }

    public void PlayBeepSound()
    {
        if (beep != null && audioSource != null)
        {
            audioSource.PlayOneShot(beep);
        }
    }
}
