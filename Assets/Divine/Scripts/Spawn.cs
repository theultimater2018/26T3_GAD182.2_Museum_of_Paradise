using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.IO;

public class Spawn : SpawnPointManager
{

   IEnumerator Instantiate()
    {
        yield return new WaitForSeconds(2f);
        int randomNumber = Random.Range(0, spawnPositions.Length);

        GameObject randomPositionObject = spawnPositions[randomNumber];

        Instantiate(spawnPrefab , randomPositionObject.transform.position , Quaternion.Euler(new Vector3(0, 180, 0)));
        spawnPrefab.SetActive(true);
        Destroy(spawnPrefab, 1f);
    }
}
