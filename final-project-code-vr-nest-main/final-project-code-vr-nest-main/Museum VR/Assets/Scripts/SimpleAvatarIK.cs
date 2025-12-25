using UnityEngine;

public class SimpleAvatarIK : MonoBehaviour
{
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;
    
    public Transform leftArm;
    public Transform rightArm;

    public Vector3 shoulderOffset = new Vector3(0.2f, -0.2f, 0); // Relative to head

    void Update()
    {
        if (head == null || leftHand == null || rightHand == null || leftArm == null || rightArm == null) return;

        UpdateArm(leftArm, leftHand, -1);
        UpdateArm(rightArm, rightHand, 1);
    }

    void UpdateArm(Transform arm, Transform hand, float side)
    {
        // Simple shoulder estimation
        Vector3 shoulderPos = head.position + (head.right * side * shoulderOffset.x) + (head.up * shoulderOffset.y) + (head.forward * shoulderOffset.z);
        
        // Position arm at midpoint
        arm.position = Vector3.Lerp(shoulderPos, hand.position, 0.5f);
        
        // Look at hand
        arm.LookAt(hand);
        
        // Scale length
        float dist = Vector3.Distance(shoulderPos, hand.position);
        arm.localScale = new Vector3(0.05f, 0.05f, dist); // Z is length
    }
}
