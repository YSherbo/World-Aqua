//This script is used to handle player movement. It allows the player to move in all directions and sprint. It also allows the player to slide in all directions.
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Movement : MonoBehaviour
{
    public Player_Management playerManagement;
    private Rigidbody rb;
    private Controls controls; // Reference pointer to central controls
    private Vector2 movementInput;
    private Vector2 slideInput;

    public float MaxSpeed = 200.0f;
    public float Acceleration = 20.0f;
    public float rotationSpeed = 3f;
    public bool idle;
    public bool isSliding;
    public bool Slidingbackwards;

    private void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        rb.useGravity = true;

        // Automatically find the global player manager in the scene if not assigned
        if (playerManagement == null)
        {
            GameObject managerObj = GameObject.Find("Manager");
            if (managerObj != null)
            {
                playerManagement = managerObj.GetComponent<Player_Management>();
            }
        }

        // Grab a reference to the centralized, shared controller instance
        if (Player_Management.SharedControls != null)
        {
            controls = Player_Management.SharedControls;
            
            // Subscribe movement inputs to the master control instance
            controls.Player.Move.performed += OnMove;
            controls.Player.Move.canceled += OnMove;
            controls.Player.Slide.performed += OnSlide;
            controls.Player.Slide.canceled += OnSlide;
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks when players are deleted
        if (controls != null)
        {
            controls.Player.Move.performed -= OnMove;
            controls.Player.Move.canceled -= OnMove;
            controls.Player.Slide.performed -= OnSlide;
            controls.Player.Slide.canceled -= OnSlide;
        }
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        // Only register movement inputs if this specific gameObject is the currently active player
        if (playerManagement != null && (playerManagement.CurrentPlayer == gameObject || playerManagement.CurrentPlayer2 == gameObject))
        {
            movementInput = context.ReadValue<Vector2>();
        }
        else
        {
            movementInput = Vector2.zero;
        }
    }

    private void OnSlide(InputAction.CallbackContext context)
    {
        if (playerManagement != null && (playerManagement.CurrentPlayer == gameObject || playerManagement.CurrentPlayer2 == gameObject))
        {
            slideInput = context.ReadValue<Vector2>();
        }
        else
        {
            slideInput = Vector2.zero;
        }
    }

    private void Update()
    {
        if (playerManagement == null || controls == null) return;

        bool isCurrent = (playerManagement.CurrentPlayer == gameObject || playerManagement.CurrentPlayer2 == gameObject);

        if (isCurrent && movementInput != Vector2.zero && !controls.Player.CareBall.IsPressed())
        {
            idle = false;
            isSliding = false;
            ApplyMovement(movementInput);
        }
        else if (isCurrent && slideInput != Vector2.zero && !controls.Player.CareBall.IsPressed())
        {
            idle = false;
            isSliding = true;
            ApplySlide(slideInput);
        }
        else
        {
            ApplyIdleState();
        }
    }

    private void ApplyMovement(Vector2 input)
    {
        Quaternion targetQuaternion = Quaternion.identity;

        if (input.y > 0 && input.x == 0) // Up (W)
            targetQuaternion = Quaternion.Euler(90, 0, -90);
        else if (input.y < 0 && input.x == 0) // Down (S)
            targetQuaternion = Quaternion.Euler(90, 0, 90);
        else if (input.x < 0 && input.y == 0) // Left (A)
            targetQuaternion = Quaternion.Euler(90, 0, 0);
        else if (input.x > 0 && input.y == 0) // Right (D)
            targetQuaternion = Quaternion.Euler(90, 0, 180);
        else if (input.y > 0 && input.x < 0) // Up + Left (W+A)
            targetQuaternion = Quaternion.Euler(90, 0, -45);
        else if (input.y > 0 && input.x > 0) // Up + Right (W+D)
            targetQuaternion = Quaternion.Euler(90, 0, -135);
        else if (input.y < 0 && input.x < 0) // Down + Left (S+A)
            targetQuaternion = Quaternion.Euler(90, 0, 45);
        else if (input.y < 0 && input.x > 0) // Down + Right (S+D)
            targetQuaternion = Quaternion.Euler(90, 0, 135);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetQuaternion, rotationSpeed * Time.deltaTime);

        float currentAcc = Acceleration;
        if (controls.Player.Sprint.IsPressed())
        {
            currentAcc += 10f;
        }

        Vector3 moveDirection = new Vector3(input.y, 0, -input.x) * currentAcc;
        rb.AddForce(moveDirection, ForceMode.Force);

        if (rb.velocity.magnitude > MaxSpeed)
            rb.velocity = rb.velocity.normalized * MaxSpeed;
    }

    private void ApplySlide(Vector2 input)
    {
        Quaternion targetQuaternion = Quaternion.identity;

        if (input.y > 0 && input.x == 0) // Up (W)
            targetQuaternion = Quaternion.Euler(90, 0, -90);
        else if (input.y < 0 && input.x == 0) // Down (S)
            targetQuaternion = Quaternion.Euler(90, 0, 90);
        else if (input.x < 0 && input.y == 0) // Left (A)
            targetQuaternion = Quaternion.Euler(90, 0, 0);
        else if (input.x > 0 && input.y == 0) // Right (D)
            targetQuaternion = Quaternion.Euler(90, 0, 180);
        else if (input.y > 0 && input.x < 0) // Up + Left (W+A)
            targetQuaternion = Quaternion.Euler(90, 0, -45);
        else if (input.y > 0 && input.x > 0) // Up + Right (W+D)
            targetQuaternion = Quaternion.Euler(90, 0, -135);
        else if (input.y < 0 && input.x < 0) // Down + Left (S+A)
            targetQuaternion = Quaternion.Euler(90, 0, 45);
        else if (input.y < 0 && input.x > 0) // Down + Right (S+D)
            targetQuaternion = Quaternion.Euler(90, 0, 135);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetQuaternion, rotationSpeed * Time.deltaTime);

        Vector3 moveDirection = new Vector3(input.y, 0, -input.x) * Acceleration;
        rb.AddForce(moveDirection, ForceMode.Force);

        if (rb.velocity.magnitude > MaxSpeed)
            rb.velocity = rb.velocity.normalized * MaxSpeed;
    }

    private void ApplyIdleState()
    {
        float originalY = transform.rotation.eulerAngles.y;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, originalY, 0), rotationSpeed * Time.deltaTime);

        rb.velocity = new Vector3(0, rb.velocity.y, 0);
        rb.angularVelocity = Vector3.zero;
        idle = true;
        isSliding = false;
    }
}