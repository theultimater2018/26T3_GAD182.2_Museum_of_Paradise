using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    private Light flickerLight;

    [Header("Intensity Range")]
    public float minIntensity = 0.5f;
    public float maxIntensity = 2f;

    [Header("Flicker Speed")]
    public float flickerSpeed = 0.05f;

    [Header("Object")]
    public GameObject targetObject;

    private float timer;

    void Start()
    {
        flickerLight = GetComponent<Light>();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            flickerLight.intensity = Random.Range(minIntensity, maxIntensity);
            timer = flickerSpeed;
        }

        if (flickerLight.intensity <=10f)
        {
            targetObject.SetActive(true);
            Debug.Log("Object appear");
        }
        else
        {
            targetObject.SetActive(false);
            Debug.Log("Object gone");
        }
    }
}
