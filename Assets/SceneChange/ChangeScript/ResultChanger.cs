using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultChanger : MonoBehaviour
{
    public ArmSceneTrigger armscene;
    private bool isPush = false;

    private void Update()
    {
        if (armscene.GetIsActive() == true && isPush == true)
        {
            SceneManager.LoadScene("TitleScene");
            Debug.Log("ƒV[ƒ“‚ğ‘JˆÚ‚µ‚Ü‚·");
            armscene.SetIsActive(false);
        }
    }
    public void OnPush()
    {
        isPush = true;
    }
}
