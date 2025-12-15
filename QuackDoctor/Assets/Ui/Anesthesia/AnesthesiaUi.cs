using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
    private bool isWaitForFirstSpace;

    // Start is called before the first frame update
    void Start()
    {
        slider.value = 1f;

        isUp = false;    
        isCoolTime = true;
        isWaitForFirstSpace = true;

        timer = downDuration;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (isWaitForFirstSpace)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                isWaitForFirstSpace = false;
                isUp = false;          
                timer = downDuration; 
            }
            return;
        }
        SetCoolTime(isCoolTime);
        if (isUp&&isCoolTime==true)
        {
            timer += Time.deltaTime;
            slider.value = Mathf.Clamp01(timer / duration);

            if (slider.value >= 1f && Input.GetKey(KeyCode.Space))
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
