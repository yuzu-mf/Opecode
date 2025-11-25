using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleChanger : MonoBehaviour
{
    public ArmSceneTrigger armscene;
    private bool isPush = false;
    private bool isEndPush = false;
    private void Update()
    {
        if (armscene.GetIsActive() == true && isPush == true)
        {
            SceneManager.LoadScene("Play2Scene");
            Debug.Log("ƒV[ƒ“‚ğ‘JˆÚ‚µ‚Ü‚·");
            armscene.SetIsActive(false);
        }

        if(isEndPush==true)
        {
            Application.Quit();
        }

    }
    public void OnPush()
    {
        isPush = true;
    }
    
    public void EndPush()
    {
        isEndPush = true;
    }
}
