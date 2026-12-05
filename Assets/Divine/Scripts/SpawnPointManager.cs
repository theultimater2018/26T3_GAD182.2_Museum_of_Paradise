using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.IO;


public class SpawnPointManager : MonoBehaviour
{
 
 [SerializeField] public GameObject spawnPrefab;
 
    
   

   void Update()
   {
        Instantiate(spawnPrefab, new Vector3(5, 1, -9), Quaternion.identity);
   }
}
