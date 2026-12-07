using System.Collections;
using Unity.Hierarchy;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    [Header("Object")]
    [SerializeField] private GameObject Light;

    [SerializeField] private Transform LightSpawnPoint;

    public float SpawnRate = 5f;
    public float StartPoint = 0f;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(Light, transform.position, transform.rotation);
        }
        
    }
}
