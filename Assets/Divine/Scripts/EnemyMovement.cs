using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
 public Transform player;
 public float speed = 3f;

    void Update()
    {
        if (player != null)
        {
            // Move towards the player
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);


        }
    }
}