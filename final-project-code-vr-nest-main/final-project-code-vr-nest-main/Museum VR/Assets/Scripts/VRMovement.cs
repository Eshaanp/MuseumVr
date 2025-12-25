using UnityEngine;
using UnityEngine.InputSystem;

public class VRMovement : MonoBehaviour
{

    //basic vr movement and snapmovement
    public float moveSpeed = 2f;
    public float snapTurnAmount = 45f;
    public float gravity = -9.81f;
    public float groundedOffset = 0.1f;

    private CharacterController controller;
    private VrControls controls;
    private Transform cameraTransform;

    private float verticalVelocity;

    private void Awake()
    {
        controls = new VrControls();
    }

    private void OnEnable()
    {
        controls.XR.Enable();
    }

    private void OnDisable()
    {
        controls.XR.Disable();
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        HandleMovement();
        HandleGravity();
        HandleSnapTurn();
    }

    //movement 
    void HandleMovement()
    {
        Vector2 input = controls.XR.Move.ReadValue<Vector2>();

        Vector3 forward = new Vector3(cameraTransform.forward.x, 0, cameraTransform.forward.z).normalized;
        Vector3 right = new Vector3(cameraTransform.right.x, 0, cameraTransform.right.z).normalized;

        Vector3 move = forward * input.y + right * input.x;
        move *= moveSpeed;

        //gravity
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }

    //gravity handling with floor layer
    void HandleGravity()
    {
        bool isGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            controller.height / 2 + groundedOffset,
            LayerMask.GetMask("floor")   
        );

        if (isGrounded)
        {
            if (verticalVelocity < 0)
                verticalVelocity = -1f;   
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }

    bool canSnap = true;

    //snap turning 
    void HandleSnapTurn()
    {
        Vector2 input = controls.XR.Snap.ReadValue<Vector2>();

        if (Mathf.Abs(input.x) > 0.8f && canSnap)
        {
            transform.Rotate(0, input.x > 0 ? snapTurnAmount : -snapTurnAmount, 0);
            canSnap = false;
            Invoke(nameof(ResetSnap), 0.25f);
        }
    }

    void ResetSnap() => canSnap = true;
}
