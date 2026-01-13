using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;


public class StartTimer : MonoBehaviour
{
    private float time = 4.0f;
    public Image leapThree;
    public Image leapTwo;
    public Image leapOne;
    public Image leapStart;

    public Image mocopiThree;
    public Image mocopiTwo;
    public Image mocopiOne;
    public Image mocopiStart;

    private bool starttimer=false;

    // Start is called before the first frame update
    void Start()
    {
        leapThree.gameObject.SetActive(false);
        leapTwo.gameObject.SetActive(false);
        leapOne.gameObject.SetActive(false);
        leapStart.gameObject.SetActive(false);

        mocopiThree.gameObject.SetActive(false);
        mocopiTwo.gameObject.SetActive(false);
        mocopiOne.gameObject.SetActive(false);
        mocopiStart.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        time -= Time.deltaTime;
        if(time > 3 )
        {
            leapThree.gameObject.SetActive(true);
            mocopiThree.gameObject.SetActive(true);

            //UnityEngine.Debug.Log(3);
        }
        else if(time > 2 )
        {
            leapThree.gameObject.SetActive(false);
            mocopiThree.gameObject.SetActive(false);

            leapTwo.gameObject.SetActive(true);
            mocopiTwo.gameObject.SetActive(true);
        }
        else if (time > 1)
        {
            leapTwo.gameObject.SetActive(false);
            mocopiTwo.gameObject.SetActive(false);

            leapOne.gameObject.SetActive(true);
            mocopiOne.gameObject.SetActive(true);
        }
        else if(time>0)
        {
            leapOne.gameObject.SetActive(false);
            mocopiOne.gameObject.SetActive(false);

            leapStart.gameObject.SetActive(true);
            mocopiStart.gameObject.SetActive(true);
        }
        else 
        {
            leapStart.gameObject.SetActive(false);
            mocopiStart.gameObject.SetActive(false);
            starttimer = true;
        }
    }
    public bool SetStartTime()
    {
        return starttimer;
    } 
}
