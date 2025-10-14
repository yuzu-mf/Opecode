using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateObject : MonoBehaviour
{
    public GameObject obj;
    private float dis=0.5f;
    private List<GameObject> spawnedObjects = new List<GameObject>();

    // Update is called once per frame
    void Update()
    {
        // まだオブジェクトがなければ生成
        if (spawnedObjects.Count == 0)
        {
            SpawnNewObject();
            return;
        }

        // 最後に生成したオブジェクトとの距離をチェック
        GameObject lastObject = spawnedObjects[spawnedObjects.Count - 1];
        float distance = Vector3.Distance(transform.position, lastObject.transform.position);

        if (distance >= dis)
        {
            SpawnNewObject();
        }
    }
    void SpawnNewObject()
    {
        // 生成位置は常にマネージャの位置
        GameObject objec = Instantiate(obj, transform.position, Quaternion.identity);
        spawnedObjects.Add(objec);
    }
}
