using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class TimerUI : MonoBehaviour
{
    public Timer timer;
    public Image tenMin;
    public Image oneMin;
    public Image tenSec;
    public Image oneSec;
    public Sprite[] numsprite;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int min = Mathf.FloorToInt(timer.timer / 60f);
        int sec = Mathf.FloorToInt(timer.timer % 60f);

        tenMin.sprite = numsprite[min / 10];
        oneMin.sprite = numsprite[min % 10];

        tenSec.sprite = numsprite[sec / 10];
        oneSec.sprite = numsprite[sec % 10];

    }
}
