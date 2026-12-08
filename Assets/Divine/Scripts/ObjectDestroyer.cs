using UnityEngine;

public class ObjectDestroyer : MonoBehaviour
{
    [SerializeField] private float range = 20f;
    
    
    private void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * range, Color.red);

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range))
    {
        if (hit.collider.CompareTag("Monster"))
        {
            Destroy(hit.collider.gameObject, 1f);
        }
    }
    }

    
}
