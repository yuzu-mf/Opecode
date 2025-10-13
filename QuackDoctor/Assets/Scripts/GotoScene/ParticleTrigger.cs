using UnityEngine;

public class ParticleTrigger : MonoBehaviour
{
    [SerializeField] private GameObject particlePrefab; // 再生するパーティクルのプレハブ
    [SerializeField] private Transform spawnPoint;      // パーティクルを出す位置（空の場合は自分の位置）

    private GameObject particleInstance;

    void Update()
    {
        // 今はスペースキーを押したら再生
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlayParticleOnce();
        }
    }

    /// <summary>
    /// パーティクルを一度だけ再生
    /// </summary>
    private void PlayParticleOnce()
    {
        if (particlePrefab == null)
        {
            Debug.LogWarning("particlePrefab が設定されていません。");
            return;
        }

        // すでにインスタンスがある場合は消す（再生成防止）
        if (particleInstance != null)
        {
            Destroy(particleInstance);
        }

        // パーティクル生成
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        particleInstance = Instantiate(particlePrefab, pos, Quaternion.identity);

        // ParticleSystem があれば自動で再生
        var ps = particleInstance.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Play();
            // パーティクルの寿命が終わったら自動で削除
            Destroy(particleInstance, ps.main.duration + ps.main.startLifetime.constantMax);
        }
    }
}