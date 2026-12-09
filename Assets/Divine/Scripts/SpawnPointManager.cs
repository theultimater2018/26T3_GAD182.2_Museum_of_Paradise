using UnityEngine;
using System.Collections.Generic;
using System.Collections;



public class SpawnPointManager : MonoBehaviour
{

    public ObjectDestroyer objectDestroyerScript;
 [SerializeField] public GameObject[] spawnPositions;
 [SerializeField] public GameObject spawnPrefab;

 public float timer;

 public float sceneTimer;
 

 bool isSpawning = false;
 
 void Start()
 {
    StartCoroutine(DelayedInstantiate());

    timer = 3;
   
    
 }


    void Update()
    {
        OnOff();
       
    }
        IEnumerator DelayedInstantiate()
    {
            
        yield return new WaitForSeconds(3f);
        int randomNumber = Random.Range(0, spawnPositions.Length);

        GameObject randomPositionObject = spawnPositions[randomNumber];
        GameObject spawnInstance = Instantiate(spawnPrefab , randomPositionObject.transform.position , Quaternion.Euler(new Vector3(0, 180, 0)));
        
        Destroy(spawnInstance, 10f);
    }

    public void OnOff()
    {
      if (timer <= 0 && objectDestroyerScript.isDestroyed == true)
        {
           
            StartCoroutine(DelayedInstantiate());
            timer = 3;
            
            
        }

        else if (timer <= 0 && objectDestroyerScript.isDestroyed == false)
        {
            
        }

        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }

        if (timer == 0)
        {
            timer = 3;
        }
    }}

       



   
    


