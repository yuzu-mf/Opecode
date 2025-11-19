using UnityEngine;
using UnityEngine.SceneManagement;
#pragma warning disable IDE0051

public class NewGameManager : MonoBehaviour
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

    [Header("プレハブ - 移植用臓器")]
    [SerializeField] GameObject organPrefab;

    [Header("プレハブ - 皮膚")]
    [SerializeField] GameObject skinObject;

    [Header("スクリプト - UIチェック参照")]
    [SerializeField] private CheckImageUi checkImageUi;

#pragma warning disable IDE0052
    private GameObject currentWoundParticle;
    private GameObject spawnedOrgan;
#pragma warning restore IDE0052

    public StartTimer starttimer;

    private enum Step
    {
        Start,
        Mes,
        Bone,
        Organ,
        Syringe,
        Complete
    }

    private Step currentStep = Step.Mes;

    private void Awake()
    {
        // Inspectorで設定されていない場合、自動で検索
        if (checkImageUi == null)
        {
            checkImageUi = FindObjectOfType<CheckImageUi>();
            if (checkImageUi == null)
            {
                Debug.LogError("CheckImageUi がシーン内に見つかりません！");
            }
            else
            {
                Debug.Log("CheckImageUi を自動検出しました: " + checkImageUi.name);
            }
        }
    }

    private void Update()
    {
        if (starttimer.SetStartTime() == true)
        {
            switch (currentStep)
            {
                case Step.Mes:
                    if (AreTagsIntersecting("mes", "skin", 0.4f))
                    {
                        Debug.Log("骨折治療ステップへ");
                        currentWoundParticle = Instantiate(woundParticlePrefab, boneHealPoint.position, Quaternion.identity);
                        currentStep = Step.Bone;
                        //Destroy(skinObject);

                        // StomachCheck呼び出し
                        if (checkImageUi != null)
                        {
                            checkImageUi.StomachCheck();
                            Debug.Log("StomachCheck() 呼び出し完了");
                        }
                    }
                    break;

                case Step.Bone:
                    if (IsTagNear("houtai", boneHealPoint.position, 0.3f))
                    {
                        CompleteStepKossetu(boneHealPoint.position);
                        Debug.Log("臓器移植ステップへ");

                        spawnedOrgan = Instantiate(organPrefab, organHealPoint.position, Quaternion.identity);
                        currentWoundParticle = Instantiate(woundParticlePrefab, organHealPoint.position, Quaternion.identity);

                        // fractureCheck呼び出し
                        if (checkImageUi != null)
                        {
                            checkImageUi.FractureCheck();
                            Debug.Log("FractureCheck() 呼び出し完了");
                        }

                        currentStep = Step.Organ;
                    }
                    break;

                case Step.Organ:
                    if (IsTagNear("NewOrgan", organHealPoint.position, 0.3f))
                    {
                        CompleteStep(organHealPoint.position);
                        Debug.Log("注射治療ステップへ");

                        currentWoundParticle = Instantiate(woundParticlePrefab, syringeHealPoint.position, Quaternion.identity);

                        if (checkImageUi != null)
                        {
                            checkImageUi.TransplantCheck();
                            Debug.Log("TransplantCheck() 呼び出し完了");
                        }

                        currentStep = Step.Syringe;
                    }
                    break;

                case Step.Syringe:
                    if (IsTagNear("syringe", syringeHealPoint.position, 0.3f))
                    {
                        CompleteStep(syringeHealPoint.position);
                        Debug.Log("治療完了！Resultシーンへ");

                        if (checkImageUi != null)
                        {
                            checkImageUi.InjectionCheck();
                            Debug.Log("InjectionCheck() 呼び出し完了");
                        }

                        RefereeManager.isWinner = true;

                        SceneManager.LoadScene("ResultScene");

                        currentStep = Step.Complete;
                    }
                    break;
            }
        }
    }

    private bool IsTagNear(string tag, Vector3 targetPos, float range)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        foreach (var obj in objs)
        {
            if (Vector3.Distance(obj.transform.position, targetPos) <= range)
                return true;
        }
        return false;
    }

    private void CompleteStep(Vector3 targetPos)
    {
        if (currentWoundParticle != null)
        {
            Destroy(currentWoundParticle);
        }
        Instantiate(healParticlePrefab, targetPos, Quaternion.identity);
    }

    private void CompleteStepKossetu(Vector3 targetPos)
    {
        if (currentWoundParticle != null)
        {
            Destroy(currentWoundParticle);
        }
        Instantiate(houtaiParticlePrefab, targetPos, Quaternion.identity);
    }

    private bool AreTagsIntersecting(string tagA, string tagB, float range)
    {
        GameObject[] objsA = GameObject.FindGameObjectsWithTag(tagA);
        GameObject[] objsB = GameObject.FindGameObjectsWithTag(tagB);

        foreach (var a in objsA)
        {
            foreach (var b in objsB)
            {
                if (Vector3.Distance(a.transform.position, b.transform.position) <= range)
                    return true;
            }
        }
        return false;
    }
}