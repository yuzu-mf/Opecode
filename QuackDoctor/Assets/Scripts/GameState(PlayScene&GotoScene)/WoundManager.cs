using UnityEngine;
using System.Collections.Generic;

public class WoundManager : MonoBehaviour
{
    [Header("患部候補位置(5つ)")]
    [SerializeField] private Transform[] woundPositions = new Transform[5];

    [Header("パーティクルプレハブ")]
    [SerializeField] private GameObject redParticlePrefab;   // 患部表示用（ループあり）
    [SerializeField] private GameObject healParticlePrefab;  // 治癒用（ループなし）

    [Header("骨折用トリガープレハブ")]
    [SerializeField] private GameObject fractureTriggerPrefab;

    public enum WoundType
    {
        Fracture,   // 骨折
        Injection,  // 注射
        Transplant  // 移植
    }

    private Dictionary<WoundType, Transform> woundSpots = new Dictionary<WoundType, Transform>();
    private GameObject activeParticle; // 現在治療中のパーティクル
    private Transform activeTarget;    // 現在パーティクルが追従すべき Transform

    /// <summary>
    /// 患部をランダムに決定（骨折・注射・移植の3つをそれぞれ1地点ずつ）
    /// </summary>
    public void DecideAllWounds()
    {
        woundSpots.Clear();
        ClearParticle();

        if (woundPositions == null || woundPositions.Length == 0)
        {
            Debug.LogWarning("患部位置が設定されていません！");
            return;
        }

        // 重複しないようにランダム抽選
        List<Transform> availablePositions = new List<Transform>(woundPositions);

        foreach (WoundType type in System.Enum.GetValues(typeof(WoundType)))
        {
            if (availablePositions.Count == 0)
            {
                Debug.LogWarning("候補位置が不足しています。");
                break;
            }

            int randIndex = Random.Range(0, availablePositions.Count);
            Transform pos = availablePositions[randIndex];
            availablePositions.RemoveAt(randIndex); // 被り防止

            woundSpots[type] = pos;
            Debug.Log($"[患部決定] 種類:{type} / 位置:{pos.name}({pos.position})");
        }
    }

    /// <summary>
    /// 指定した種類の患部位置を取得
    /// </summary>
    public Transform GetWoundPosition(WoundType type)
    {
        // 登録済みならそのまま返す
        if (woundSpots.TryGetValue(type, out Transform pos))
        {
            return pos;
        }

        Debug.LogWarning($"患部位置が未設定：{type}");
        return null;
    }

    /// <summary>
    /// 指定種類の患部に赤パーティクルを表示（ループあり・追従あり）
    /// </summary>
    public void ShowActiveWound(WoundType type)
    {
        ClearParticle();

        Transform pos = GetWoundPosition(type);
        if (pos == null)
        {
            Debug.LogWarning($"患部位置が未設定：{type}");
            return;
        }

        if (redParticlePrefab != null)
        {
            activeParticle = Instantiate(redParticlePrefab, pos.position, Quaternion.Euler(-90f, 0f, 0f));
            activeTarget = pos;
            Debug.Log($"{type} の患部に赤パーティクル表示（追従開始）");
        }
    }

    /// <summary>
    /// 指定種類の患部で治癒パーティクルを再生
    /// </summary>
    public void PlayHealParticle(WoundType type)
    {
        Transform pos = GetWoundPosition(type);
        if (pos == null) return;

        ClearParticle();

        if (healParticlePrefab != null)
        {
            Instantiate(healParticlePrefab, pos.position, Quaternion.identity);
            Debug.Log($"{type} の患部が治癒！");
        }
    }

    private void ClearParticle()
    {
        if (activeParticle != null)
        {
            Destroy(activeParticle);
            activeParticle = null;
            activeTarget = null;
        }
    }

    private void Update()
    {
        if (activeParticle != null && activeTarget != null)
        {
            activeParticle.transform.position = activeTarget.position;
        }
    }

    public GameObject GetFractureTriggerPrefab() => fractureTriggerPrefab;
}