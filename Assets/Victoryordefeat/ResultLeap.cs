using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResultLeap : MonoBehaviour
{
    public Image win;
    public Image lose;
    private bool judge;
    // Start is called before the first frame update
    void Start()
    {
        judge = RefereeManager.isWinner;
        win.gameObject.SetActive(judge);
        lose.gameObject.SetActive(!judge);
    }

    public bool Judge()
    {
        return judge;
    }
}
