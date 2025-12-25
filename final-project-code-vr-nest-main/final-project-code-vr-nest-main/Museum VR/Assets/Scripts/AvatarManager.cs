using UnityEngine;

public class AvatarManager : MonoBehaviour
{
    public GameObject avatarPrefab;
    public Transform spawnPoint;
    public Transform avatarParent;

    private GameObject currentAvatar;

    void Start()
    {
        if (avatarPrefab != null)
        {
            // Instantiate the avatar at the spawn point or zero if none provided
            Vector3 position = spawnPoint ? spawnPoint.position : Vector3.zero;
            Quaternion rotation = spawnPoint ? spawnPoint.rotation : Quaternion.identity;
            
            currentAvatar = Instantiate(avatarPrefab, position, rotation);
            
            if (avatarParent != null)
            {
                currentAvatar.transform.SetParent(avatarParent, false);
                currentAvatar.transform.localPosition = Vector3.zero;
                currentAvatar.transform.localRotation = Quaternion.identity;
            }

            // Assign hands to HandControl
            HandControl handControl = FindFirstObjectByType<HandControl>();
            if (handControl != null)
            {
                VRAvatar avatarComponent = currentAvatar.GetComponent<VRAvatar>();
                if (avatarComponent != null)
                {
                    handControl.leftHand = avatarComponent.leftHand.gameObject;
                    handControl.rightHand = avatarComponent.rightHand.gameObject;
                }
            }
        }
    }
}
