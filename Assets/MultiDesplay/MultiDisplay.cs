using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiDisplay : MonoBehaviour
{
    // Start is called before the first frame update
    private static MultiDisplay instance;

    void Awake()
    {
        // すでに存在していたら破棄（シングルトン化）
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // シーンをまたいでも残す
    }

    void Start()
    {
        Debug.Log("displays connected: " + Display.displays.Length);

        // 2画面目以降を有効化
        for (int i = 1; i < Display.displays.Length; i++)
        {
            Display.displays[i].Activate();
        }
    }
}
