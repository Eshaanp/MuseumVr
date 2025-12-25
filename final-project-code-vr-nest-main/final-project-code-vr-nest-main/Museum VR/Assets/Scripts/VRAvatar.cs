using UnityEngine;

public class VRAvatar : MonoBehaviour
{
    [Header("Visuals")]
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;

    [Header("Tracking Targets")]
    public Transform headTarget;
    public Transform leftHandTarget;
    public Transform rightHandTarget;

    void Update()
    {
        if (head && headTarget)
        {
            head.position = headTarget.position;
            head.rotation = headTarget.rotation;
        }
        if (leftHand && leftHandTarget)
        {
            leftHand.position = leftHandTarget.position;
            leftHand.rotation = leftHandTarget.rotation;
        }
        if (rightHand && rightHandTarget)
        {
            rightHand.position = rightHandTarget.position;
            rightHand.rotation = rightHandTarget.rotation;
        }
    }
}
