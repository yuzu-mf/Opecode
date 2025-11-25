using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleChanger : MonoBehaviour
{
    public ArmSceneTrigger armscene;
    private bool isPush = false;
    private bool isEndPush = false;
    private float openDoor=3.1f;
    public Animation anim;
    private void Update()
    {
        if (armscene.GetIsActive() == true && isPush == true)
        {
            openDoor -= Time.deltaTime;
            anim.Play("Door");
            if (openDoor<0)
            {
                SceneManager.LoadScene("Play2Scene");
                Debug.Log("ƒV[ƒ“‚ð‘JˆÚ‚µ‚Ü‚·");
                armscene.SetIsActive(false);
            }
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
