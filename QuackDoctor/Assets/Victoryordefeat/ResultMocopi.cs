using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ResultMocopi : MonoBehaviour
{
    public Image win;
    public Image lose;
    // Start is called before the first frame update
    void Start()
    {
        bool judge = RefereeManager.isWinner;
        win.gameObject.SetActive(!judge);
        lose.gameObject.SetActive(judge);
    }
}
