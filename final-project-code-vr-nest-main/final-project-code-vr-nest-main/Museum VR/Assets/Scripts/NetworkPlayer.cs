using Unity.Netcode;
using UnityEngine;

public class NetworkPlayer : NetworkBehaviour
{
    [Header("Local Rig (your existing XRRig)")]
    public GameObject xrRig;
    public Transform head;           // Camera
    public Transform leftHand;       // LeftHand
    public Transform rightHand;      // RightHand

    [Header("Remote Avatar (what others see)")]
    public Transform remoteHead;
    public Transform remoteLeftHand;
    public Transform remoteRightHand;

    // Networked head pose
    private NetworkVariable<Vector3> headPos =
        new NetworkVariable<Vector3>(writePerm: NetworkVariableWritePermission.Owner);
    private NetworkVariable<Quaternion> headRot =
        new NetworkVariable<Quaternion>(writePerm: NetworkVariableWritePermission.Owner);

    // Networked left hand pose
    private NetworkVariable<Vector3> leftHandPos =
        new NetworkVariable<Vector3>(writePerm: NetworkVariableWritePermission.Owner);
    private NetworkVariable<Quaternion> leftHandRot =
        new NetworkVariable<Quaternion>(writePerm: NetworkVariableWritePermission.Owner);

    // Networked right hand pose
    private NetworkVariable<Vector3> rightHandPos =
        new NetworkVariable<Vector3>(writePerm: NetworkVariableWritePermission.Owner);
    private NetworkVariable<Quaternion> rightHandRot =
        new NetworkVariable<Quaternion>(writePerm: NetworkVariableWritePermission.Owner);

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsOwner)
        {
            // Local player: enable rig & camera, hide remote avatar
            if (xrRig != null) xrRig.SetActive(true);
            SetRemoteAvatarActive(false);
        }
        else
        {
            // Remote players: disable input/camera rig, show avatar
            if (xrRig != null) xrRig.SetActive(false);
            SetRemoteAvatarActive(true);
        }
    }

    private void SetRemoteAvatarActive(bool active)
    {
        if (remoteHead != null) remoteHead.gameObject.SetActive(active);
        if (remoteLeftHand != null) remoteLeftHand.gameObject.SetActive(active);
        if (remoteRightHand != null) remoteRightHand.gameObject.SetActive(active);
    }

    private void Update()
    {
        if (!IsSpawned) return;

        if (IsOwner)
        {
            // Write local poses into network variables
            if (head != null)
            {
                headPos.Value = head.position;
                headRot.Value = head.rotation;
            }

            if (leftHand != null)
            {
                leftHandPos.Value = leftHand.position;
                leftHandRot.Value = leftHand.rotation;
            }

            if (rightHand != null)
            {
                rightHandPos.Value = rightHand.position;
                rightHandRot.Value = rightHand.rotation;
            }
        }
        else
        {
            // Apply network poses to remote avatar
            if (remoteHead != null)
            {
                remoteHead.position = headPos.Value;
                remoteHead.rotation = headRot.Value;
            }

            if (remoteLeftHand != null)
            {
                remoteLeftHand.position = leftHandPos.Value;
                remoteLeftHand.rotation = leftHandRot.Value;
            }

            if (remoteRightHand != null)
            {
                remoteRightHand.position = rightHandPos.Value;
                remoteRightHand.rotation = rightHandRot.Value;
            }
        }
    }
}
