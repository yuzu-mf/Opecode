using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleChanger : MonoBehaviour
{
   public void OnPush()
    {
        SceneManager.LoadScene("SelectScene");
    }
}
