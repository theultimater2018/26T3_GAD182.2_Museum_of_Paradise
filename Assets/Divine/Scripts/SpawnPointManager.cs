using UnityEngine;
using System.Collections.Generic;
using System.Collections;



public class SpawnPointManager : MonoBehaviour
{
 public GameObject[] spawnPositions;
 [SerializeField] public GameObject spawnPrefab;
 
 void Start()
 {
    StartCoroutine(Instantiate());
 }


IEnumerator Instantiate()
    {
        yield return new WaitForSeconds(2f);
        int randomNumber = Random.Range(0, spawnPositions.Length);

        GameObject randomPositionObject = spawnPositions[randomNumber];

        Instantiate(spawnPrefab , randomPositionObject.transform.position , Quaternion.Euler(new Vector3(0, 180, 0)));
        spawnPrefab.SetActive(true);
    }


}
