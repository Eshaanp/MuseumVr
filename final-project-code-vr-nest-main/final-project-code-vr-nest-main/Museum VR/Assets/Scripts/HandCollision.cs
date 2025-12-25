using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class HandCollision : MonoBehaviour
{

    //Controls vr hand selections for multiple objects

    public bool isCollidingWithAttraction = false;
    public bool isCollidingWithAnswer = false;

    public AttractionName attractionName;
    public HuntManager huntManager;
    public GameObject Button;
    public GameObject Restart;
    public GameObject Quit;
    public GameObject Minus;
    public GameObject Plus;

    public Transform player;
    public Transform teleportSpot;

    [Header("Laser Settings")]
    public float rayDistance = 5f;
    public float laserThickness = 0.01f;
    public Color laserColor = Color.green;

    public bool castIsOn = false;
    public bool isOnRestart = false;
    public bool isOnQuit = false;
    public bool isOnMinus = false;
    public bool isOnPlus = false;

    private LineRenderer lr;


    private Renderer lastHighlighted;
    private Color originalColor;
    public float brightnessMultiplier = 1.5f; // adjust in Inspector
 

    private void Start()
    {
        // Setup hunts
        if (huntManager == null)
        {
            huntManager = FindFirstObjectByType<HuntManager>();
        }
        if (Button == null)
        {
            GameObject canvas = GameObject.Find("CanvasHunt");
            if (canvas != null)
            {
                Transform btn = canvas.transform.Find("Button");
                if (btn != null) Button = btn.gameObject;
            }
        }

        // Setup laser
        lr = GetComponent<LineRenderer>();
        lr.startWidth = laserThickness;
        lr.endWidth = laserThickness;
        lr.positionCount = 2;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = laserColor;
        lr.endColor = laserColor;
    }

    private void Update()
    {
        //check is casting, if not reset functions
        if (castIsOn)
        {
            CastLaser();
        }
        else
        {
            lr.SetPosition(0, transform.position);
            lr.SetPosition(1, transform.position);

            isCollidingWithAttraction = false;
            isCollidingWithAnswer = false;
            isOnRestart = false;
            isOnQuit = false;
            isOnPlus = false;
            isOnMinus = false;

            ClearHighlight();
        }
    }

    //Cast ray and check which tag its touching
    void CastLaser()
    {
        RaycastHit hit;
        Vector3 start = transform.position;
        Vector3 direction = transform.forward;

        isCollidingWithAttraction = false;
        isCollidingWithAnswer = false;

        Vector3 end = start + direction * rayDistance;

        if (Physics.Raycast(start, direction, out hit, rayDistance))
        {
            end = hit.point;

            // Attraction Logic 
            if (hit.collider.CompareTag("attraction"))
            {
                isCollidingWithAttraction = true;

                AttractionName an = hit.collider.GetComponent<AttractionName>();
                if (an != null)
                {
                    attractionName = an;
                    if (an.huntClue)
                        isCollidingWithAnswer = true;
                }

                HighlightObject(hit.collider.GetComponent<Renderer>());
            }
            else
            {
                ClearHighlight();
            }

            //Button Logic
            if (hit.collider.CompareTag("Button"))
            {
                if (Button != null)
                    Button.SetActive(false);

                StartCoroutine(huntManager.PickCluesSequentially());
            }

            //Start Button
            if (hit.collider.CompareTag("Start"))
                player.position = teleportSpot.position;



            //Restart Button
            if (hit.collider.CompareTag("Restart"))
                isOnRestart = true;
            else
                isOnRestart = false;

            //Quit Button
            if (hit.collider.CompareTag("Quit"))
                isOnQuit = true;
            else
                isOnQuit = false;

            //Minus Button
            if (hit.collider.CompareTag("Minus"))
                isOnMinus = true;
            else
                isOnMinus = false;

            //Plus Button
            if (hit.collider.CompareTag("Plus"))
                isOnPlus = true;
            else
                isOnPlus = false;
        }
        else
        {
            ClearHighlight();
        }

        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
    }


    //BRIGHTNESS HIGHLIGHT FUNCTIONS
    void Brighten(Renderer rend)
    {
        rend.material.color = originalColor * brightnessMultiplier;
    }

    void Restore(Renderer rend)
    {
        rend.material.color = originalColor;
    }

    void HighlightObject(Renderer rend)
    {
        if (rend == null)
        {
            ClearHighlight();
            return;
        }

        //If hitting a new object, restore the previous one
        if (lastHighlighted != null && lastHighlighted != rend)
        {
            Restore(lastHighlighted);
        }

        //If highlighting for the first time
        if (lastHighlighted != rend)
        {
            originalColor = rend.material.color;
            Brighten(rend);
        }

        lastHighlighted = rend;
    }

    void ClearHighlight()
    {
        if (lastHighlighted != null)
        {
            Restore(lastHighlighted);
            lastHighlighted = null;
        }
    }
}
