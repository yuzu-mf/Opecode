using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public StartTimer starttimer;
    public float timer = 0.0f;
    private float endTimer=180;
    // Start is called before the first frame update
    void Start()
    {
        timer = endTimer;
    }

    // Update is called once per frame
    void Update()
    {
        if(timer > 0.0f&&starttimer.SetStartTime()==true)
        {
            timer -= Time.deltaTime;
            if(timer < 0.0f)
            {
                RefereeManager.isWinner = false;
                SceneManager.LoadScene("ResultScene");
            }
        }
    }
}
