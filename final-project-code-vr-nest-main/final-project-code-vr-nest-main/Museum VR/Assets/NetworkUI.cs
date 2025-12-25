using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UI;

public class NetworkUI : MonoBehaviour
{
    [Header("Optional UI")]
    public Button hostButton;
    public Button joinButton;

    [Tooltip("Local IP address of the host Quest, e.g., 192.168.0.10")]
    public string hostIpAddress = "192.168.0.10";

    private void Awake()
    {
        if (hostButton != null)
            hostButton.onClick.AddListener(OnHostClicked);

        if (joinButton != null)
            joinButton.onClick.AddListener(OnJoinClicked);
    }

    public void OnHostClicked()
    {
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        // Bind to any local address as host
        transport.SetConnectionData("0.0.0.0", 7777);
        NetworkManager.Singleton.StartHost();
        Debug.Log("Started HOST");
    }

    public void OnJoinClicked()
    {
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData(hostIpAddress, 7777);
        NetworkManager.Singleton.StartClient();
        Debug.Log($"Started CLIENT, connecting to {hostIpAddress}");
    }
}