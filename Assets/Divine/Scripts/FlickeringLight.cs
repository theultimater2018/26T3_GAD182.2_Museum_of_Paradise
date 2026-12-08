using UnityEngine;
using Unity.Collections;

public class FlickeringLight : MonoBehaviour
{
   
    public Light flashlight;
    public float minTime;
    public float maxTime;
    public float Timer;

    public AudioClip LightAudio;
    public AudioSource AS;

    void Start()
    {
        Timer = Random.Range(minTime, maxTime);
    }

    void Update()
    {
        FlickerLight();
    }

    void FlickerLight()
    {
        if (Timer >0)
            Timer -= Time.deltaTime;

        if (Timer <= 0)
        {
            flashlight.enabled = !flashlight.enabled;
            Timer = Random.Range(minTime, maxTime);
            AS.PlayOneShot(LightAudio);
        }
    }








}
