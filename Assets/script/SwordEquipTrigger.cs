using UnityEngine;
using Mocopi.Receiver;

public class SwordEquipTrigger : MonoBehaviour
{
    public MocopiAvatar mocopiAvatar;
    public GameObject swordPrefab;

    private bool hasEquipped = false;

    void Update()
    {
        if (mocopiAvatar == null || mocopiAvatar.RightHandTransform == null || hasEquipped)
            return;

        Transform head = mocopiAvatar.HeadTransform;
        Transform rightHand = mocopiAvatar.RightHandTransform;

        if (head != null && rightHand.position.y > head.position.y + 0.1f)
        {
            EquipSwordToRightHand();
            hasEquipped = true;
        }
    }

    void EquipSwordToRightHand()
    {
        Transform rightHand = mocopiAvatar.RightHandTransform;
        if (rightHand == null || swordPrefab == null) return;

        GameObject sword = Instantiate(swordPrefab, rightHand);
        sword.transform.localPosition = new Vector3(0f, 0f, 0f); // è‚É‡‚í‚¹‚Ä’²®
        sword.transform.localRotation = Quaternion.identity;

        Debug.Log("Œ•‚ğ‰Eè‚É‘•”õ‚µ‚Ü‚µ‚½I");
    }
}

