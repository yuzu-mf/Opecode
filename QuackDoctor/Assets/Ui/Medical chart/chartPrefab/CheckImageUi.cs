using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckImageUi : MonoBehaviour
{
    //チェックあり
    [SerializeField] Image fractureCheck;
    [SerializeField] Image transplantCheck;
    [SerializeField] Image injectionCheck;
    [SerializeField] Image stomachCheck;

    //チェックなし
    [SerializeField] Image fractureNoCheck;
    [SerializeField] Image transplantNoCheck;
    [SerializeField] Image injectionNoCheck;
    [SerializeField] Image stomachNoCheck;

    //ライン
    [SerializeField] Image fractureLine;
    [SerializeField] Image transplantLine;
    [SerializeField] Image injectionLine;
    [SerializeField] Image stomachLine;

    //別のマネージャー召喚
    [SerializeField] private ItemUiSelectManager itemUiManager;

    private float fillSpeed = 0.5f; // 伸びる速さ
    private bool isStomachFilling = false;
    private bool isFractureFilling = false;
    private bool isTransplantFilling = false;
    private bool isInjectionFilling = false;

    // Start is called before the first frame update
    void Start()
    {
        //チェックがある物は最初は非表示
        stomachCheck.gameObject.SetActive(false);
        fractureCheck.gameObject.SetActive(false);
        transplantCheck.gameObject.SetActive(false);
        injectionCheck.gameObject.SetActive(false);

        //チェックがない物は最初は表示
        stomachNoCheck.gameObject.SetActive(true);
        fractureNoCheck.gameObject.SetActive(true);
        transplantNoCheck.gameObject.SetActive(true);
        injectionNoCheck.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
<<<<<<< HEAD
        //if(Input.GetKeyDown(KeyCode.Z))
        //{
        //    FractureCheck();
        //}
        //if (Input.GetKeyDown(KeyCode.X))
        //{
        //    TransplantCheck();
        //}
        //if (Input.GetKeyDown(KeyCode.C))
        //{
        //    InjectionCheck();
        //}
=======
        if (Input.GetKeyDown(KeyCode.Z))
        {
            StomachCheck();
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            FractureCheck();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            TransplantCheck();
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            InjectionCheck();
        }
>>>>>>> origin/manato

        if (isStomachFilling)
        {
           stomachLine.fillAmount += fillSpeed * Time.deltaTime;

            if (stomachLine.fillAmount >= 1f)
            {
                stomachLine.fillAmount = 1f;
                isStomachFilling= false;
            }
        }

        if (isFractureFilling)
        {
            fractureLine.fillAmount += fillSpeed * Time.deltaTime;

            if (fractureLine.fillAmount >= 1f)
            {
               fractureLine.fillAmount = 1f;
                isFractureFilling = false;
            }
        }

        if (isTransplantFilling)
        {
            transplantLine.fillAmount += fillSpeed * Time.deltaTime;

            if (transplantLine.fillAmount >= 1f)
            {
                transplantLine.fillAmount = 1f;
                isTransplantFilling = false;
            }
        }

        if (isInjectionFilling)
        {
            injectionLine.fillAmount += fillSpeed * Time.deltaTime;

            if (injectionLine.fillAmount >= 1f)
            {
                injectionLine.fillAmount = 1f;
                isInjectionFilling = false;
            }
        }
    }

    public void StomachCheck()
    {
        isStomachFilling = true;
        stomachCheck.gameObject.SetActive(true);
        stomachNoCheck.gameObject.SetActive(false);
        itemUiManager.SelectHoutai();
    }

    public void FractureCheck()
    {
        isFractureFilling=true;
        fractureCheck.gameObject.SetActive(true);
        fractureNoCheck.gameObject.SetActive(false);
        itemUiManager.SelectOrgans();
    }

    public void TransplantCheck()
    {
        isTransplantFilling=true;
        transplantCheck.gameObject.SetActive(true);
        transplantNoCheck.gameObject.SetActive(false);
        itemUiManager.SelectSyringe();
    }

    public void InjectionCheck()
    {
        isInjectionFilling=true;
        injectionCheck.gameObject.SetActive(true);
        injectionNoCheck.gameObject.SetActive(false);
    }
}
