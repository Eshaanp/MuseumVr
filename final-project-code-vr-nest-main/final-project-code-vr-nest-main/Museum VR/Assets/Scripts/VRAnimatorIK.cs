using UnityEngine;

[RequireComponent(typeof(Animator))]
public class VRAnimatorIK : MonoBehaviour
{
    public Transform headTarget;
    public Transform leftHandTarget;
    public Transform rightHandTarget;

    public float turnSmoothness = 5f;
    public Vector3 positionOffset;
    public Vector3 rotationOffset;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void LateUpdate()
    {
        if (headTarget == null) return;

        // 1. Position Root: Follow Head's X/Z, keep Y at 0 (floor)
        // Assuming parent is the XR Rig or PlayerAvatar which is at floor level
        Vector3 targetPos = transform.parent.InverseTransformPoint(headTarget.position);
        targetPos.y = 0; 
        transform.localPosition = targetPos + positionOffset;

        // 2. Rotate Root: Follow Head's Yaw
        Vector3 headForward = headTarget.forward;
        headForward.y = 0;
        if (headForward.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(headForward);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSmoothness);
        }
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (animator == null) return;

        // Head Look
        if (headTarget != null)
        {
            animator.SetLookAtWeight(1);
            animator.SetLookAtPosition(headTarget.position + headTarget.forward);
        }

        // Left Hand
        if (leftHandTarget != null)
        {
            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1);
            animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1);
            animator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandTarget.position);
            animator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandTarget.rotation);
        }

        // Right Hand
        if (rightHandTarget != null)
        {
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 1);
            animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 1);
            animator.SetIKPosition(AvatarIKGoal.RightHand, rightHandTarget.position);
            animator.SetIKRotation(AvatarIKGoal.RightHand, rightHandTarget.rotation);
        }
    }
}
