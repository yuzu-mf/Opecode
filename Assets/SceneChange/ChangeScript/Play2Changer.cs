using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Play2Changer : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        RefereeManager.ResetResult();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RefereeManager.isWinner = false;
            SceneManager.LoadScene("ResultScene");
        }
    }
}
