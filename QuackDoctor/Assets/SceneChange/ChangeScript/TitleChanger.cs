using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleChanger : MonoBehaviour
{
    public ArmSceneTrigger armscene;
    private bool isPush = false;

    private void Update()
    {
        if (armscene.GetIsActive() == true && isPush == true)
        {
            SceneManager.LoadScene("SelectScene");
        }
    }
    public void OnPush()
    {
        isPush = true;
    }
}
