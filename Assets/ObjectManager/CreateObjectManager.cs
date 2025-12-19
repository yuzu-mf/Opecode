using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateObjectManager : MonoBehaviour
{
    public GameObject prefab;
    public float minDistance = 0.7f;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    void Update()
    {
        // nullになったオブジェクトをリストから除外
        spawnedObjects.RemoveAll(obj => obj == null);

        if (spawnedObjects.Count == 0)
        {
            SpawnNewObject();
            return;
        }

        GameObject lastObject = spawnedObjects[spawnedObjects.Count - 1];

        // lastObjectがまだ存在しているかチェック
        if (prefab != null && lastObject != null)
        {
            float distance = Vector3.Distance(transform.position, lastObject.transform.position);

            if (distance >= minDistance)
            {
                SpawnNewObject();
            }
        }
    }

    void SpawnNewObject()
    {
        GameObject obj = Instantiate(prefab, transform.position, transform.rotation);
        spawnedObjects.Add(obj);
    }
}
