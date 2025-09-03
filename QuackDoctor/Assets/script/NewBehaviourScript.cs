using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public Vector3 direction = Vector3.forward; // 移動方向
    public float speed = 5f;                    // 移動速度（単位：m/s）

    void Update()
    {
        // 等速直線運動：方向 * 速さ * 経過時間
        transform.Translate(direction.normalized * speed * Time.deltaTime);
    }
}
