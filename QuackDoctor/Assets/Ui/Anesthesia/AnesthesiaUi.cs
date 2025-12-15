using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class AnesthesiaUi : MonoBehaviour
{
    public UnityEngine.UI.Slider slider;
    private float duration = 15f;
    private float downDuration = 3f;
    private float timer = 0f;
    private float coolTimer=0f;
    private bool isUp;
    private bool isCoolTime;

    // Start is called before the first frame update
    void Start()
    {
        slider.value = 0f;
       isUp = true;
       isCoolTime = true;
    }

    // Update is called once per frame
    void Update()
    {
        SetCoolTime(isCoolTime);
        if (isUp&&isCoolTime==true)
        {
            timer += Time.deltaTime;
            slider.value = Mathf.Clamp01(timer / duration);

            if (slider.value >= 1f)
            {
                isUp = false;
                timer = downDuration;
            }
        }
        else 
        {
            timer -= Time.deltaTime;
            slider.value = Mathf.Clamp01(timer / downDuration);

            if (slider.value <= 0f)
            {
                isUp = true;
                timer = 0f;
                isCoolTime = false;
            }
        }
    }
    private void SetCoolTime(bool time)
    {
        if (!time)
        {
            coolTimer += Time.deltaTime;
            if (coolTimer >= 5f)
            {
                isCoolTime = true;
                coolTimer = 0f;       
            }
            return;
        }
    }
}
