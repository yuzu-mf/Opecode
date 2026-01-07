using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeapObjectActive : MonoBehaviour
{
    public ResultLeap result;
    //•‰‚¯‚½‚Æ‚«
    [Header("”s–k")]
    [SerializeField] private GameObject lose;
    [Header("Ÿ—˜")]
    [SerializeField] private GameObject win;

    // Start is called before the first frame update
    void Start()
    {
        lose.SetActive(false);
        win.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //true‚©‚¿ false‚Ü‚¯
        if (result.Judge() == false)
        {
            lose.gameObject.SetActive(true);
        }
        else
        {
            win.gameObject.SetActive(true);
        }
    }
}
