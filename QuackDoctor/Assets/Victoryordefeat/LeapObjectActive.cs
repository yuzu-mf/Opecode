using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeapObjectActive : MonoBehaviour
{
    public ResultLeap result;
    //ïâÇØÇΩÇ∆Ç´
    [Header("îsñkéû")]
    [SerializeField] private GameObject koushi;
    [SerializeField] private GameObject floor;
    [SerializeField] private GameObject wall;

    // Start is called before the first frame update
    void Start()
    {
        koushi.SetActive(false);
        floor.SetActive(false);
        wall.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //falseïâÇØ trueèüÇø
        if (result == true)
        {
            koushi.gameObject.SetActive(true);
            floor.gameObject.SetActive(true);
            wall.gameObject.SetActive(true);
        }
        else
        {

        }
    }
}
