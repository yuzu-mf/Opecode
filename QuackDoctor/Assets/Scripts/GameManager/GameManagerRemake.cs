using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerRemake : MonoBehaviour
{
    [Header("治療箇所（座標）")]
    [SerializeField] Transform boneHealPoint;
    [SerializeField] Transform organHealPoint;
    [SerializeField] Transform syringeHealPoint;
    [SerializeField] Transform patientCenter;

    [Header("プレハブ - パーティクル")]
    [SerializeField] GameObject healParticlePrefab;
    [SerializeField] GameObject woundParticlePrefab;
    [SerializeField] GameObject houtaiParticlePrefab;
    [SerializeField] GameObject bloodSplashParticlePrefab;

    [Header("プレハブ - 皮膚")]
    [SerializeField] GameObject skinPrefab;

    [Header("スクリプト参照")]
    [SerializeField] private CheckImageUi checkImageUi;
    public StartTimer startTimer;

    private GameObject currentWoundParticle;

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
    }

    private void Update()
    {
        if (!startTimer.SetStartTime()) return;

        switch (currentStep)
        {
            case Step.Mes:
                if (AreTagsIntersecting("mes", "skin", 0.4f))
                {
                    SplashStep(patientCenter.position, bloodSplashParticlePrefab);
                    NextStep(Step.Bone, boneHealPoint.position);
                    skinPrefab.SetActive(false);
                    checkImageUi?.StomachCheck();
                }
                break;

            case Step.Bone:
                if (IsTagNear("houtai", boneHealPoint.position, 0.3f))
                {
                    CompleteBoneStep(boneHealPoint.position);
                    NextStep(Step.Organ, organHealPoint.position);
                    checkImageUi?.FractureCheck();
                }
                break;

            case Step.Organ:
                bool isNewOrganIn = IsTagNear("NewOrgan", organHealPoint.position, 0.3f);
                bool isOldOrganGone = !IsTagStillNear("organ", organHealPoint.position, 0.3f);

                // 条件：
                // NewOrgan が範囲内に入っている
                // Organ が範囲外に出ている
                if (isNewOrganIn && isOldOrganGone)
                {
                    CompleteStep(organHealPoint.position, healParticlePrefab);
                    NextStep(Step.Syringe, syringeHealPoint.position);
                    checkImageUi?.TransplantCheck();
                }
                break;

            case Step.Syringe:
                if (IsTagNear("syringe", syringeHealPoint.position, 0.3f))
                {
                    CompleteStep(syringeHealPoint.position, healParticlePrefab);
                    checkImageUi?.InjectionCheck();
                    RefereeManager.isWinner = true;

                    Debug.Log("治療完了！ResultSceneへ");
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

        if (currentWoundParticle != null)
            Destroy(currentWoundParticle);

        currentWoundParticle = Instantiate(woundParticlePrefab, woundPos, Quaternion.identity);
    }

    private void SplashStep(Vector3 pos, GameObject splashEffect)
    {
        if (bloodSplashParticlePrefab != null) Destroy(bloodSplashParticlePrefab);
        Instantiate(splashEffect, pos, Quaternion.identity);
    }

    private void CompleteStep(Vector3 pos, GameObject healEffect)
    {
        if (currentWoundParticle != null) Destroy(currentWoundParticle);
        Instantiate(healEffect, pos, Quaternion.identity);
    }

    private void CompleteBoneStep(Vector3 pos)
    {
        if (currentWoundParticle != null) Destroy(currentWoundParticle);
        Instantiate(houtaiParticlePrefab, pos, Quaternion.identity);
    }

    private bool IsTagNear(string tag, Vector3 target, float range)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        foreach (var o in objs)
        {
            if (Vector3.Distance(o.transform.position, target) <= range)
                return true;
        }
        return false;
    }

    private bool AreTagsIntersecting(string tagA, string tagB, float range)
    {
        GameObject[] aObjs = GameObject.FindGameObjectsWithTag(tagA);
        GameObject[] bObjs = GameObject.FindGameObjectsWithTag(tagB);

        foreach (var a in aObjs)
        {
            foreach (var b in bObjs)
            {
                if (Vector3.Distance(a.transform.position, b.transform.position) <= range)
                    return true;
            }
        }
        return false;
    }

    // Organ が範囲内に残っているか確認（false = 出た）
    private bool IsTagStillNear(string tag, Vector3 target, float range)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        foreach (var o in objs)
        {
            if (Vector3.Distance(o.transform.position, target) <= range)
                return true;    // まだ範囲内にある
        }
        return false;           // すべて範囲外に出た
    }
}