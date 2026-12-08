using UnityEngine;

public class MoceLeft : MonoBehaviour
{

    public float speed = 2f;
    public float slowdownRate = 0.1f; // How fast it slows down

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        // Start slowing down after 30 seconds
        if (timer >= 15f)
        {
            speed -= slowdownRate * Time.deltaTime;

            // Prevent speed from going below 0
            speed = Mathf.Max(speed, 0f);
        }

        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }
}
