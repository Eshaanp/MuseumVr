using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class VRDeviceTracker : MonoBehaviour
{
    public Transform headTarget;
    public Transform leftHandTarget;
    public Transform rightHandTarget;

    public Vector3 headOffset;
    public Vector3 handOffset;

    void Update()
    {
        UpdateTransform(XRNode.Head, headTarget, headOffset);
        UpdateTransform(XRNode.LeftHand, leftHandTarget, handOffset);
        UpdateTransform(XRNode.RightHand, rightHandTarget, handOffset);
    }

    void UpdateTransform(XRNode node, Transform target, Vector3 offset)
    {
        if (target == null) return;

        InputDevice device = InputDevices.GetDeviceAtXRNode(node);
        if (device.isValid)
        {
            if (device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 position))
            {
                target.localPosition = position + offset;
            }
            if (device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation))
            {
                target.localRotation = rotation;
            }
        }
    }
}
