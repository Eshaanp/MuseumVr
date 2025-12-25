using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;

public class HandControl : MonoBehaviour
{
    //maps controller buttons
    
    private VrControls controls;
    public FollowPlayer npc;

    public GameObject robotNpc;


    public GameObject leftHand;
    public GameObject rightHand;

    public HuntManager scavergerHuntManager;

    //Menu options
    public GameObject panel_ui;
    public AudioSource musicSource;
    public float volumeStep = 0.1f;
    public bool isMenuOn = false;

    //Add txt to speech as strech goal
    //public TextToSpeech txtSpeech;

    public int playerToNpcDistance = 8;
    private void Awake()
    {
        controls = new VrControls();

        //left grip checks if robot can talk to player and calls robot speech
        controls.XR.Grip.performed += ctx =>
        {
            Debug.Log("gripLeft");
            //check robot speech
            if (checkRobot())
            {
                Debug.Log("valid distance and not walking");
                if (leftHand.GetComponent<HandCollision>().isCollidingWithAttraction == true)
                {
                    Debug.Log("talking left");
                    robotNpc.GetComponent<RobotScripts>().SetDialogue(leftHand.GetComponent<HandCollision>().attractionName);
                } else if (rightHand.GetComponent<HandCollision>().isCollidingWithAttraction == true)
                {
                    Debug.Log("talking right");
                    robotNpc.GetComponent<RobotScripts>().SetDialogue(rightHand.GetComponent<HandCollision>().attractionName);
                }
            }
            
            /*
            //selecting hunt answer
            if(leftHand.GetComponent<HandCollision>().isCollidingWithAttraction == true && leftHand.GetComponent<HandCollision>().isCollidingWithAnswer == true)
            {
                Debug.Log("FOUND ANSWER SUCCSESS");
                leftHand.GetComponent<HandCollision>().isCollidingWithAnswer = false;
                leftHand.GetComponent<HandCollision>().attractionName.huntClue = false;
                //set 
            } else if (rightHand.GetComponent<HandCollision>().isCollidingWithAttraction == true && rightHand.GetComponent<HandCollision>().isCollidingWithAnswer == true)
            {

                Debug.Log("FOUND ANSWER SUCCSESS");
                rightHand.GetComponent<HandCollision>().isCollidingWithAnswer = false;
                rightHand.GetComponent<HandCollision>().attractionName.huntClue = false;

            }*/


        };

        //right grip confirms answers for selected objects in scavenger hunt
        controls.XR.GripRight.performed += ctx =>
        {

            //selecting hunt answer
            Debug.Log("gripRight");
            if (leftHand.GetComponent<HandCollision>().isCollidingWithAttraction == true && leftHand.GetComponent<HandCollision>().isCollidingWithAnswer == true)
            {
                Debug.Log("FOUND ANSWER SUCCSESS");
                leftHand.GetComponent<HandCollision>().isCollidingWithAnswer = false;
                leftHand.GetComponent<HandCollision>().attractionName.huntClue = false;
                
            }
            else if (rightHand.GetComponent<HandCollision>().isCollidingWithAttraction == true && rightHand.GetComponent<HandCollision>().isCollidingWithAnswer == true)
            {

                Debug.Log("FOUND ANSWER SUCCSESS");
                rightHand.GetComponent<HandCollision>().isCollidingWithAnswer = false;
                rightHand.GetComponent<HandCollision>().attractionName.huntClue = false;

            }
        };


        //A button calls robot to player, or does menu selection when the menu is on 
        controls.XR.AButton.performed += ctx =>
        {
            Debug.Log("A");

            if (isMenuOn == false)
            {
                if (npc != null)
                {
                    npc.ToggleFollow();
                    robotNpc.GetComponent<RobotWalking>().isMoving = !robotNpc.GetComponent<RobotWalking>().isMoving;
                }
            }
            else //menu logic, calls functions for each menu option
            {

                if (rightHand.GetComponent<HandCollision>().isOnRestart == true || leftHand.GetComponent<HandCollision>().isOnRestart == true)
                {
                    Debug.Log("restart");
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
                if (rightHand.GetComponent<HandCollision>().isOnQuit == true || leftHand.GetComponent<HandCollision>().isOnQuit == true)
                {
                    Debug.Log("quit");
                    Application.Quit();
                }
                if (rightHand.GetComponent<HandCollision>().isOnMinus == true || leftHand.GetComponent<HandCollision>().isOnMinus == true)
                {
                    if (musicSource == null) return;

                    musicSource.volume = Mathf.Clamp(musicSource.volume - volumeStep, 0f, 1f);
                }
                if (rightHand.GetComponent<HandCollision>().isOnPlus == true || leftHand.GetComponent<HandCollision>().isOnPlus == true)
                {
                    if (musicSource == null) return;

                    musicSource.volume = Mathf.Clamp(musicSource.volume + volumeStep, 0f, 1f);
                }

            }



        };

        //left menu button opens menu
        controls.XR.Menu.performed += (d) =>
        {
            panel_ui.SetActive(!panel_ui.activeSelf);
            isMenuOn = !isMenuOn;
            //handRay.SetActive(panel_ui.activeSelf);


        };


    }

    //checks if triggers are pressed to show rays 
    void Update()
    {
        float triggerValueRight = controls.XR.TriggerRight.ReadValue<float>();

        if (triggerValueRight > 0.1f)
        {
            //Debug.Log("Right trigger held: " + triggerValue);
            rightHand.GetComponent<HandCollision>().castIsOn = true;

        } else
        {
            rightHand.GetComponent<HandCollision>().castIsOn = false;
        }

        float triggerValueLeft = controls.XR.TriggerLeft.ReadValue<float>();
        if (triggerValueLeft > 0.1f)
        {
            //Debug.Log("Left trigger held: " + triggerValue);
            leftHand.GetComponent<HandCollision>().castIsOn = true;

        }
        else
        {
            leftHand.GetComponent<HandCollision>().castIsOn = false;
        }



    }


    private void OnEnable() => controls.XR.Enable();
    private void OnDisable() => controls.XR.Disable();



    //check if robot is near player and stopped
    public bool checkRobot()
    {
        float distance = Vector3.Distance(transform.position, robotNpc.transform.position);
        if (npc.followEnabled == false && distance <= playerToNpcDistance)
        {
            return true;
        }
        return false;
    }
}
