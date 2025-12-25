using Unity.Netcode;
using UnityEngine;
using Unity.Netcode.Transports.UTP;

public class NetworkBootstrap : MonoBehaviour
{
    [Tooltip("If true, this build will automatically start as HOST.")]
    public bool startAsHost = true;

    [Tooltip("If not starting as host, connect to this IP as client.")]
    public string hostIpAddress = "192.168.0.10";

    private void Start()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null)
        {
            Debug.LogError("No NetworkManager.Singleton found in scene!");
            return;
        }

        var transport = nm.GetComponent<UnityTransport>();
        if (transport == null)
        {
            Debug.LogError("No UnityTransport found on NetworkManager!");
            return;
        }

        if (startAsHost)
        {
            // Listen on all local addresses
            transport.SetConnectionData("0.0.0.0", 7777);
            nm.StartHost();
            Debug.Log("NetworkBootstrap: Started as HOST.");
        }
        else
        {
            // Connect as client to given host IP
            transport.SetConnectionData(hostIpAddress, 7777);
            nm.StartClient();
            Debug.Log($"NetworkBootstrap: Started as CLIENT to {hostIpAddress}.");
        }
    }
}