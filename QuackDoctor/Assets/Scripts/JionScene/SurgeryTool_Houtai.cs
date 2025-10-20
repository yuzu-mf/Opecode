using UnityEngine;

// ネットワーク機能は使わないので、NetworkBehaviourではなくMonoBehaviourに変更
public class SurgeryToolHoutai : MonoBehaviour
{
    // OnTriggerEnterで当たり判定を検知する
    private void OnTriggerEnter(Collider other)
    {


        // --- Houtai（包帯）でkossetsu（骨折）を治療する ---
        // このオブジェクトが「Houtai」タグで、触れた相手が「kossetsu」タグなら処理を実行
        if (CompareTag("houtai") && other.CompareTag("kossetsu"))
        {
            // デバッグログを出力
            Debug.Log("治療しました！");
        }

        // 逆パターンも検知したいなら、これも追加すると確実だ
        // (例: このスクリプトが骨折側に付いていて、相手が包帯だった場合)
        else if (CompareTag("kossetsu") && other.CompareTag("houtai"))
        {
            Debug.Log("治療しました！");
        }
    }

    // 掴む/離すなどの処理はデバッグに関係ないので削除したぜ！
}