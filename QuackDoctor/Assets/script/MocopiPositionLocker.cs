using UnityEngine;
using Mocopi.Receiver;

/// <summary>
/// mocopiアバターの位置を指定座標に固定し、
/// 回転や手足の動きはそのまま維持するスクリプト。
/// </summary>
[RequireComponent(typeof(MocopiAvatar))]
public class MocopiPositionLocker : MonoBehaviour
{
    [Header("固定したいワールド座標（例: ベッドの上）")]
    [SerializeField] private Vector3 fixedWorldPosition = Vector3.zero;

    private MocopiAvatar mocopiAvatar;
    private HumanPoseHandler poseHandler;
    private HumanPose currentPose;

    void Start()
    {
        mocopiAvatar = GetComponent<MocopiAvatar>();

        if (mocopiAvatar.Animator == null)
        {
            Debug.LogError("MocopiPositionFixer: MocopiAvatar に Animator がありません。");
            enabled = false;
            return;
        }

        // mocopiアバターのHumanoid用PoseHandlerを作成
        poseHandler = new HumanPoseHandler(mocopiAvatar.Animator.avatar, mocopiAvatar.transform);
    }

    void LateUpdate()
    {
        if (poseHandler == null) return;

        // 現在のHumanPoseを取得
        poseHandler.GetHumanPose(ref currentPose);

        // mocopiによる位置を無視して、指定座標に固定
        currentPose.bodyPosition = fixedWorldPosition;

        // 回転や手足の動きはそのまま適用
        poseHandler.SetHumanPose(ref currentPose);
    }

    /// <summary>
    /// 固定座標を変更する（スクリプトから動的に変更可能）
    /// </summary>
    public void SetFixedPosition(Vector3 newPosition)
    {
        fixedWorldPosition = newPosition;
    }
}
