using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Watcher : MonoBehaviour
{
    //[SerializeField] private AudioSource BGM;

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;

        //SoundManager.Instance.PlayBGM(BGM);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
