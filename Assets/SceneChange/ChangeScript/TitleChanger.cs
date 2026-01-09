using LeapInternal;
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
    public Animation titleAnim;
    public Canvas startImg;
    public Canvas endImg;

    private void Update()
    {
        
        if (armscene.GetIsActive() == true && isPush == true)
        {
            openDoor -= Time.deltaTime;
            anim.Play("Door");
            titleAnim.Play("TitleCamera");
            startImg.gameObject.SetActive(false);
            endImg.gameObject.SetActive(false);
            Debug.Log("ドアドア");
            if (openDoor<0)
            {
                SceneManager.LoadScene("Play2Scene");
                Debug.Log("シーンを遷移します");
                armscene.SetIsActive(false);
            }
        }
        if (isEndPush == true)
        {
            Application.Quit();
        }
    }
    public void OnPush()
    {
        Debug.Log("押した");
        isPush = true;
    }
    public void OnPushEnd()
    {
        isEndPush = true;
    }
}
