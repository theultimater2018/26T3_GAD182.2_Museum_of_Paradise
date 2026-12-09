using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnTracker : MonoBehaviour
{
    private static int spawnCount = 0;

    private int targetSpawnCount = 3; // Set the target spawn count
    public string sceneToLoad = ""; // Set the name of the scene to load
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnCount++;
    }

    // Update is called once per frame
    void Update()
    {
        CheckSpawnCount();
    }

    public void CheckSpawnCount()
    {
        if (spawnCount == targetSpawnCount)
        {
            spawnCount = 0; // Reset the spawn count
            Debug.Log("Load the Win scene");
           SceneManager.LoadScene(sceneToLoad);
        }
    }
}
