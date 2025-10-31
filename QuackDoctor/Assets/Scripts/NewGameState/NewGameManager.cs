using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGameManager : MonoBehaviour
{
    [Header("治療箇所")]
    public Transform boneHealPoint;
    public Transform organHealPoint;
    public Transform syringeHealPoint;
    public Transform patientCenter;

    [Header("プレハブ")]
    public GameObject healParticlePrefab;
    public GameObject woundParticlePrefab;
    public GameObject organPrefab;

    private GameObject currentWoundParticle;
    private GameObject spawnedOrgan;

    private enum Step
    {
        Start,
        Mes,
        Bone,
        Organ,
        Syringe,
        Complete
    }

    private Step currentStep = Step.Start;

    void Update()
    {
        switch (currentStep)
        {
            case Step.Start:
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    Debug.Log("メスステップへ");
                    currentStep = Step.Mes;
                }
                break;

            case Step.Mes:
                if (IsTagNear("mes", patientCenter.position, 0.7f))
                {
                    Debug.Log("骨折治療ステップへ");
                    currentWoundParticle = Instantiate(woundParticlePrefab, boneHealPoint.position, Quaternion.identity);
                    currentStep = Step.Bone;
                }
                break;

            case Step.Bone:
                if (IsTagNear("houtai", boneHealPoint.position, 0.3f))
                {
                    CompleteStep(boneHealPoint.position);
                    Debug.Log("臓器移植ステップへ");

                    spawnedOrgan = Instantiate(organPrefab, organHealPoint.position, Quaternion.identity);
                    currentWoundParticle = Instantiate(woundParticlePrefab, organHealPoint.position, Quaternion.identity);
                    currentStep = Step.Organ;
                }
                break;

            case Step.Organ:
                if (IsTagNear("NewOrgan", organHealPoint.position, 0.3f))
                {
                    CompleteStep(organHealPoint.position);
                    Debug.Log("注射治療ステップへ");

                    currentWoundParticle = Instantiate(woundParticlePrefab, syringeHealPoint.position, Quaternion.identity);

                    currentStep = Step.Syringe;
                }
                break;

            case Step.Syringe:
                if (IsTagNear("syringe", syringeHealPoint.position, 0.3f))
                {
                    CompleteStep(syringeHealPoint.position);
                    Debug.Log("治療完了！Resultシーンへ");
                    RefereeManager.isWinner = true;
                    SceneManager.LoadScene("ResultScene");
                    currentStep = Step.Complete;
                }
                break;

            case Step.Complete:
                break;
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

        // 治療パーティクルをその場で一度再生
        Instantiate(healParticlePrefab, targetPos, Quaternion.identity);
    }
}