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

    //チェックなし
    [SerializeField] Image fractureNoCheck;
    [SerializeField] Image transplantNoCheck;
    [SerializeField] Image injectionNoCheck;

    //ライン
    [SerializeField] Image fractureLine;
    [SerializeField] Image transplantLine;
    [SerializeField] Image injectionLine;

    private float fillSpeed = 0.5f; // 伸びる速さ
    private bool isFractureFilling = false;
    private bool isTransplantFilling = false;
    private bool isInjectionFilling = false;

    // Start is called before the first frame update
    void Start()
    {
        //チェックがある物は最初は非表示
        fractureCheck.gameObject.SetActive(false);
        transplantCheck.gameObject.SetActive(false);
        injectionCheck.gameObject.SetActive(false);

        //チェックがない物は最初は表示
        fractureNoCheck.gameObject.SetActive(true);
        transplantNoCheck.gameObject.SetActive(true);
        injectionNoCheck.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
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

    public void FractureCheck()
    {
        isFractureFilling=true;
        fractureCheck.gameObject.SetActive(true);
        fractureNoCheck.gameObject.SetActive(false);
    }

    public void TransplantCheck()
    {
        isTransplantFilling=true;
        transplantCheck.gameObject.SetActive(true);
        transplantNoCheck.gameObject.SetActive(false);
    }

    public void InjectionCheck()
    {
        isInjectionFilling=true;
        injectionCheck.gameObject.SetActive(true);
        injectionNoCheck.gameObject.SetActive(false);
    }
}
