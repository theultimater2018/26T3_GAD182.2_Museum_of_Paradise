using UnityEngine;
using System.Collections.Generic;
using System.Collections;



public class SpawnPointManager : MonoBehaviour
{
 public GameObject[] spawnPositions;
 [SerializeField] public GameObject spawnPrefab;
 
 void Start()
 {
    int randomNumber = Random.Range(0, spawnPositions.Length);

    GameObject randomPositionObject = spawnPositions[randomNumber];

     Instantiate(spawnPrefab , randomPositionObject.transform.position , Quaternion.Euler(new Vector3(0, 45, 0)));
 }


}
