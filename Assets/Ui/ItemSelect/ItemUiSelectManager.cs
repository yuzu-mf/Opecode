using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ItemUiSelectManager : MonoBehaviour
{
    [SerializeField] private GameObject mess;
    [SerializeField] private GameObject houtai;
    [SerializeField] private GameObject organs;
    [SerializeField] private GameObject syringe;

    private void Start()
    {
        mess.SetActive(true);
        houtai.SetActive(false);
        organs.SetActive(false);
        syringe.SetActive(false);
    }

    public void SelectHoutai()
    {
        mess.SetActive(false);
        houtai.SetActive(true);
    }
    public void SelectOrgans()
    {
        houtai.SetActive(false);
        organs.SetActive(true);
    }
    public void SelectSyringe()
    {
        organs.SetActive(false);
        syringe.SetActive(true);
    }


}
