using UnityEngine;

public class PlayEffectOnTouch : MonoBehaviour
{
    //[Header("再生するエフェクト")]
    //[SerializeField] GameObject effect;
    //[SerializeField] private AudioSource SE_ATTACK;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
            //Step(transform.position, effect);
        }
    }

    private void Step(Vector3 pos, GameObject Effect)
    {
        //sif (effect != null) Destroy(effect);
        //Instantiate(Effect, pos, Quaternion.identity);

        //SoundManager.Instance.PlaySE(SE_ATTACK);
    }
}