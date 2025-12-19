using UnityEngine;

public class ParticleTrigger : MonoBehaviour
{
    // 再生するパーティクルのプレハブ
    [SerializeField] private GameObject particlePrefab;

    // パーティクルを出す位置（空の場合は自分の位置）
    [SerializeField] private Transform spawnPoint;

    private GameObject particleInstance;

    void Update()
    {
        // スペースキーで再生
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

        // すでにインスタンスがある場合は消す
        if (particleInstance != null)
        {
            Destroy(particleInstance);
        }

        // 生成するとこ
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        particleInstance = Instantiate(particlePrefab, pos, Quaternion.identity);

        // ParticleSystemがあれば自動で再生
        var ps = particleInstance.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Play();
            // 終わったら自動で削除
            Destroy(particleInstance, ps.main.duration + ps.main.startLifetime.constantMax);
        }
    }
}