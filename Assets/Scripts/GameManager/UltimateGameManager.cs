using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UltimateGameManager : MonoBehaviour
{
    [Header("治療箇所（座標）")]
    [SerializeField] Transform opeSpot;

    [Header("各判定の座標取得用")]
    [SerializeField] SkinDeleter skinDeleterScript;     // メスと皮膚
    [SerializeField] HoutaiEnter houtaiEnterScript;     // 包帯
    [SerializeField] OrganEnter organEnterScript;       // 古い臓器
    [SerializeField] NewOrganEnter newOrganEnterScript; // 新しい臓器
    [SerializeField] SyringeEnter syringeEnterScript;   // 注射器


    [Header("プレハブ - パーティクル")]
    [SerializeField] GameObject healParticlePrefab;
    [SerializeField] GameObject woundParticlePrefab;
    [SerializeField] GameObject houtaiParticlePrefab;
    [SerializeField] GameObject splushparticlePrefab;

    [Header("スクリプト参照")]
    [SerializeField] private CheckImageUi checkImageUi;
    public StartTimer startTimer;

    private GameObject currentWoundParticle;

    [Header("BGM関係")]
    [SerializeField] private AudioSource BGM1;
    [SerializeField] private AudioSource SE1; // カルテに線引く音
    [SerializeField] private AudioSource SE_KIGU;
    [SerializeField] private AudioSource SE_HEAL;
    [SerializeField] private AudioSource SE_GO_RESULT;

    private enum Step
    {
        WaitStart,
        Mes,
        Bone,
        Organ,
        Syringe,
        Complete
    }

    private Step currentStep = Step.WaitStart;

    private void Awake()
    {
        if (checkImageUi == null)
        {
            checkImageUi = FindObjectOfType<CheckImageUi>();
            if (checkImageUi == null)
            {
                Debug.LogError("CheckImageUi がシーンに存在しません");
            }
        }
    }

    private void Start()
    {
        currentStep = Step.Mes;
        Debug.Log("ゲーム開始待機中...");

        SoundManager.Instance.PlayBGM(BGM1);
    }

    private void Update()
    {
        switch (currentStep)
        {
            case Step.Mes:
                if (skinDeleterScript.ConsumeObjectEnter())
                {
                    Debug.Log("腹切ったでぇ");
                    SoundManager.Instance.PlaySE(SE1);
                    SoundManager.Instance.PlaySE(SE_HEAL);
                    PlayParticle(opeSpot.position, splushparticlePrefab);
                    checkImageUi?.StomachCheck();
                    NextStep(Step.Bone, opeSpot.position);
                }
                break;

            case Step.Bone:
                if (houtaiEnterScript.IsObjectEnter())
                {
                    Debug.Log("包帯巻いたでぇ");
                    SoundManager.Instance.PlaySE(SE1);
                    SoundManager.Instance.PlaySE(SE_HEAL);
                    PlayParticle(opeSpot.position, healParticlePrefab);
                    checkImageUi?.FractureCheck();
                    NextStep(Step.Organ, opeSpot.position);
                }
                break;

            case Step.Organ:
                // 新しい臓器がエリアに入っているか
                bool isNewOrganEnter = newOrganEnterScript.IsObjectEnter();
                // 古い臓器がエリアから出ているか
                bool isOrganExit = organEnterScript.IsObjectExit();

                if (isNewOrganEnter && isOrganExit)
                {
                    Debug.Log("移植したでぇ");
                    SoundManager.Instance.PlaySE(SE1);
                    SoundManager.Instance.PlaySE(SE_HEAL);
                    PlayParticle(opeSpot.position, healParticlePrefab);
                    NextStep(Step.Syringe, opeSpot.position);
                    checkImageUi?.TransplantCheck();
                }
                break;

            case Step.Syringe:
                if (syringeEnterScript.IsObjectEnter())
                {
                    SoundManager.Instance.PlaySE(SE_HEAL);
                    SoundManager.Instance.PlaySE(SE_GO_RESULT);

                    PlayParticle(opeSpot.position, healParticlePrefab);

                    checkImageUi?.InjectionCheck();
                    RefereeManager.isWinner = true;

                    Debug.Log("治療完了！ResultScene行くでぇ");
                    SceneManager.LoadScene("ResultScene");
                    currentStep = Step.Complete;
                }
                break;
        }
    }

    // ================ 呼び出し関数 ================ //

    private void NextStep(Step next, Vector3 woundPos)
    {
        Debug.Log($"{next} ステップへ移行");
        currentStep = next;

        //if (currentWoundParticle != null)
        //    Destroy(currentWoundParticle);

        //currentWoundParticle = Instantiate(woundParticlePrefab, woundPos, Quaternion.identity);
        if (currentWoundParticle != null)
        {
            Destroy(currentWoundParticle);
            currentWoundParticle = null;
        }

        currentWoundParticle =
            Instantiate(woundParticlePrefab, woundPos, Quaternion.identity);
    }

    private void PlayParticle(Vector3 pos, GameObject effect)
    {
        //if (effect != null) Destroy(effect);
        //Instantiate(effect, pos, Quaternion.identity);
        if (effect == null) return;

        GameObject instance =
            Instantiate(effect, pos, Quaternion.identity);

        Destroy(instance, 2f); // ← パーティクル寿命
    }




}
