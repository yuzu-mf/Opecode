using UnityEngine;
using System.Collections.Generic;

public class WoundManager : MonoBehaviour
{
    [Header("患部候補位置(5つ)")]
    [SerializeField] private Transform[] woundPositions = new Transform[5];

    [Header("パーティクルプレハブ")]
    [SerializeField] private GameObject redParticlePrefab;   // 患部表示用（ループあり）
    [SerializeField] private GameObject healParticlePrefab;  // 治癒用（ループなし）

    public enum WoundType
    {
        Fracture,   // 骨折
        Injection,  // 注射
        Transplant  // 移植
    }

    private Dictionary<WoundType, Transform> woundSpots = new Dictionary<WoundType, Transform>();
    private GameObject activeParticle; // 現在治療中のパーティクル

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

        foreach (WoundType type in System.Enum.GetValues(typeof(WoundType)))
        {
            Transform pos = woundPositions[Random.Range(0, woundPositions.Length)];
            woundSpots[type] = pos;
            Debug.Log($"[患部決定] 種類:{type} / 位置:{pos.name}({pos.position})");
        }
    }

    /// <summary>
    /// 指定した種類の患部位置を取得
    /// </summary>
    public Transform GetWoundPosition(WoundType type)
    {
        return woundSpots.ContainsKey(type) ? woundSpots[type] : null;
    }

    /// <summary>
    /// 指定種類の患部に赤パーティクルを表示（ループあり）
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
            activeParticle = Instantiate(redParticlePrefab, pos.position, Quaternion.identity);
            Debug.Log($" {type} の患部に赤パーティクル表示");
        }
    }

    /// <summary>
    /// 指定種類の患部で治癒パーティクルを再生（ループなし）
    /// </summary>
    public void PlayHealParticle(WoundType type)
    {
        Transform pos = GetWoundPosition(type);
        if (pos == null) return;

        ClearParticle();

        if (healParticlePrefab != null)
        {
            Instantiate(healParticlePrefab, pos.position, Quaternion.identity);
            Debug.Log($" {type} の患部が治癒！");
        }
    }

    /// <summary>
    /// 現在の赤パーティクルを削除
    /// </summary>
    private void ClearParticle()
    {
        if (activeParticle != null)
        {
            Destroy(activeParticle);
            activeParticle = null;
        }
    }
}