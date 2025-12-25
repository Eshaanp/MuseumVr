using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject panel_ui;

    public GameObject handRay;
    private VrControls vrControl;

    private GameObject currentRaycast;
    void Awake()
    {


        vrControl = new VrControls();

        vrControl.XR.Menu.performed += (d) =>
        {
            panel_ui.SetActive(!panel_ui.activeSelf);

            handRay.SetActive(panel_ui.activeSelf);


        };

        vrControl.XR.LTrigger.performed += d =>
        {
            if (!handRay.activeSelf)
            {
                return;
            }

            if (currentRaycast != null && currentRaycast.transform.CompareTag("VRButton"))
            {
                switch (currentRaycast.name)
                {
                    case "Restart":
                        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                        break;
                    case "Quit":
                        Application.Quit();
                        break;
                }
            }
        };

    }
    private void OnEnable() => vrControl.XR.Enable();
    private void OnDisable() => vrControl.XR.Disable();

    void Update()
    {
        /*
        var p1 = handRay.transform.position;
        var p2 = handRay.transform.position + handRay.transform.forward*10;

        if(Physics.Raycast(p1,handRay.transform.forward,out RaycastHit h,10))
        {
            p2 = h.point;
            currentRaycast=h.transform.gameObject;

             handRay.GetComponent<LineRenderer>().SetPosition(1,new Vector3(0,0,h.distance));
        }
        else
        {
            currentRaycast =null;
             handRay.GetComponent<LineRenderer>().SetPosition(1,new Vector3(0,0,10));
        }
            */
          
    }

}
