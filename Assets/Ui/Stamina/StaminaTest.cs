using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StaminaTest : MonoBehaviour
{
    public Slider stamina;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.DownArrow))
        {
            stamina.value -= 1;
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            stamina.value += 1;
        }
    }
}
