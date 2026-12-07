using UnityEngine;

public class Beeping : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip engine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

        void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }
    

    // Update is called once per frame
    void Update()
    {
        CarEngine();
    }

    public void CarEngine()
    { 
        if (engine != null && audioSource != null)
        {
            audioSource.PlayOneShot(engine);

          //  audioSource.clip = engine;
           // audioSource.Play();
           // audioSource.Stop();
        }
}
}
