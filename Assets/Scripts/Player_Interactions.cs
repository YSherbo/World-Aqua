// Purpose: This script is used to handle player interactions with the ball. It allows the player to pick up, throw, and pass the ball. It also allows the player to block when not holding the ball.
using Fusion.Fluid;
using UnityEngine;
using UnityEngine.Rendering;

public class Player_Interactions : MonoBehaviour
{
    [Header("Required References (Drag & Drop or auto-found)")]
    public Player_Movement playerMovement;
    public Receive_Script receiveScript;
    public Player_Management playerManagement;
    public GameObject Hand;
    public GameObject Front;
    public GameObject ball;
    public GameObject Hitbox;
    public GameObject BlockHitbox;
    public GameObject CrossHitbox;
    private Controls controls; // Reference pointer to central controls
    public bool holdingBall;
    
    [Header("Base Forces")]
    public float throwForce = 30.0f;
    public float lobForce = 10.0f;
    public float passForce = 2.0f;
    public bool careBall;

    [Header("Charge & Trajectory Settings")]
    public LineRenderer lineRenderer;
    public float maxChargeTime = 1.5f; // Time in seconds to reach full power
    public int trajectoryResolution = 40;
    public float trajectoryTimeStep = 0.05f;

    // Internal state tracking for hold-to-charge mechanics
    private enum ChargeAction { None, Pass, Shoot, Lob }
    private ChargeAction currentChargeAction = ChargeAction.None;
    private float chargeTime = 0f;

    void Start()
    {
        // 1. Get Player Movement Component
        playerMovement = GetComponent<Player_Movement>();
        if (playerMovement == null)
        {
            Debug.LogError($"[Player_Interactions] Missing 'Player_Movement' component on {gameObject.name}!", this);
        }

        // 2. Safely find Hitbox and Receive_Script
        Transform hitboxTransform = transform.Find("Hitbox");
        if (hitboxTransform != null)
        {
            Hitbox = hitboxTransform.gameObject;
            receiveScript = Hitbox.GetComponent<Receive_Script>();
            if (receiveScript == null)
            {
                Debug.LogError($"[Player_Interactions] 'Hitbox' child found, but it is missing a 'Receive_Script' component!", Hitbox);
            }
        }
        else
        {
            Debug.LogError($"[Player_Interactions] Missing child GameObject named exact 'Hitbox' on {gameObject.name}!", this);
        }

        // 3. Safely find Block Hitbox
        Transform blockTransform = transform.Find("Block Hitbox");
        if (blockTransform != null)
        {
            BlockHitbox = blockTransform.gameObject;
        }
        else
        {
            Debug.LogError($"[Player_Interactions] Missing child GameObject named exact 'Block Hitbox' on {gameObject.name}!", this);
        }

        // 4. Safely find Cross Hitbox
        Transform crossTransform = transform.Find("Cross Hitbox");
        if (crossTransform != null)
        {
            CrossHitbox = crossTransform.gameObject;
        }
        else
        {
            Debug.LogError($"[Player_Interactions] Missing child GameObject named exact 'Cross Hitbox' on {gameObject.name}!", this);
        }

        // 5. Safely find global Manager
        GameObject managerObj = GameObject.Find("Manager");
        if (managerObj != null)
        {
            playerManagement = managerObj.GetComponent<Player_Management>();
            if (playerManagement == null)
            {
                Debug.LogError($"[Player_Interactions] Found 'Manager' GameObject, but it is missing the 'Player_Management' script component!", managerObj);
            }
        }
        else
        {
            Debug.LogError("[Player_Interactions] Could not find a global GameObject named exactly 'Manager' in the hierarchy!", this);
        }

        // 6. Access the Central Shared Input Controls
        if (Player_Management.SharedControls != null)
        {
            controls = Player_Management.SharedControls;
        }
        else
        {
            Debug.LogError($"[Player_Interactions] SharedControls is not initialized on Player_Management for {gameObject.name}!", this);
        }

        // Fail-safe initialization for Line Renderer if not assigned manually
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }

    void Update()
    {
        // Safety guard: if crucial structural setup failed in Start(), stop Update execution to prevent flooding exceptions
        if (playerMovement == null || playerManagement == null || controls == null) return;

        //Get Ball
        if (receiveScript != null && receiveScript.Ball != null)
        {
            ball = receiveScript.Ball;
        }

        //Drop Ball When Moving
        if (!playerMovement.idle && holdingBall && !playerMovement.isSliding)
        {
            if (ball != null && Front != null)
            {
                ball.transform.parent = Front.transform;
                ball.transform.localPosition = Vector3.zero;
            }
        }
        else if (!playerMovement.idle && holdingBall && playerMovement.isSliding)
        {
            if (ball != null && Hand != null)
            {
                ball.transform.parent = Hand.transform;
                ball.transform.localPosition = Vector3.zero;
            }
        }
        else if (playerMovement.idle && holdingBall && !playerMovement.isSliding)
        {
            if (ball != null && Hand != null)
            {
                ball.transform.parent = Hand.transform;
                ball.transform.localPosition = Vector3.zero;
            }
        }

        //Disable Hitbox When Holding Ball
        if (Hand != null && Front != null && Hitbox != null)
        {
            if (Hand.transform.childCount > 0 || Front.transform.childCount > 0)
            {
                Hitbox.SetActive(false);
                holdingBall = true;
            }
            else if (Hand.transform.childCount == 0 && Front.transform.childCount == 0)
            {
                Hitbox.SetActive(true);
                holdingBall = false;
            }
        }

        //Enable Controls When Player Is Active
        if (playerManagement.CurrentPlayer == gameObject || playerManagement.CurrentPlayer2 == gameObject)
        {
            if (holdingBall)
            {
                HandleHoldingBallCharging();
            }
            else
            {
                HandleNotHoldingBallActions();
            }
        }
    }

    private void HandleHoldingBallCharging()
    {
        if (controls == null || ball == null) return;

        // 1. Detect Initial Button Down Phase
        if (currentChargeAction == ChargeAction.None)
        {
            if (controls.Player.Pass.IsPressed())
            {
                currentChargeAction = ChargeAction.Pass;
                chargeTime = 0f;
            }
            else if (controls.Player.Shoot.IsPressed())
            {
                currentChargeAction = ChargeAction.Shoot;
                chargeTime = 0f;
            }
            else if (controls.Player.LobPass.IsPressed())
            {
                currentChargeAction = ChargeAction.Lob;
                chargeTime = 0f;
            }
            else if (controls.Player.CareBall.IsPressed() && playerMovement.idle)
            {
                careBall = true;
            }

            if (!controls.Player.CareBall.IsPressed() && careBall)
            {
                careBall = false;
            }
        }

        // 2. Active Charging Phase
        if (currentChargeAction != ChargeAction.None)
        {
            chargeTime += Time.deltaTime;
            float chargeRatio = Mathf.Clamp01(chargeTime / maxChargeTime);

            Vector3 computedForceVector = Vector3.zero;
            Rigidbody ballRb = ball.GetComponent<Rigidbody>();
            float ballMass = ballRb != null ? ballRb.mass : 1.0f;

            // Calculate profiles dynamically based on timing and intent
            switch (currentChargeAction)
            {
                case ChargeAction.Pass:
                    float dynamicPassForce = Mathf.Lerp(passForce * 0.4f, passForce, chargeRatio);
                    Vector3 passDirection = Quaternion.AngleAxis(-12f, transform.right) * transform.forward;
                    computedForceVector = passDirection * dynamicPassForce;
                    break;

                case ChargeAction.Shoot:
                    float dynamicShootForce = Mathf.Lerp(throwForce * 0.3f, throwForce, chargeRatio);
                    float dynamicShootAngle = Mathf.Lerp(8f, 28f, chargeRatio); 
                    Vector3 shootDirection = Quaternion.AngleAxis(-dynamicShootAngle, transform.right) * transform.forward;
                    computedForceVector = shootDirection * dynamicShootForce;
                    break;

                case ChargeAction.Lob:
                    float dynamicLobForce = Mathf.Lerp(lobForce * 0.3f, lobForce, chargeRatio);
                    Vector3 lobDirection = Quaternion.AngleAxis(-45f, transform.right) * transform.forward;
                    computedForceVector = lobDirection * dynamicLobForce;
                    break;
            }

            // Project current visual physics arc starting at Hand position
            if (Hand != null)
            {
                DrawTrajectory(computedForceVector, ballMass);
            }

            // 3. Release Detection Phase
            bool buttonReleased = false;
            if (currentChargeAction == ChargeAction.Pass && !controls.Player.Pass.IsPressed()) buttonReleased = true;
            if (currentChargeAction == ChargeAction.Shoot && !controls.Player.Shoot.IsPressed()) buttonReleased = true;
            if (currentChargeAction == ChargeAction.Lob && !controls.Player.LobPass.IsPressed()) buttonReleased = true;

            if (buttonReleased && ballRb != null)
            {
                // Pre-force actions
                ballRb.constraints = RigidbodyConstraints.None;
                ballRb.useGravity = true;
                ballRb.isKinematic = false;
                
                BasicFluidInteractor fluidInteractor = ball.GetComponent<BasicFluidInteractor>();
                if (fluidInteractor != null)
                {
                    fluidInteractor.enabled = true;
                }

                // Apply dynamic force calculation
                ballRb.AddForce(computedForceVector, ForceMode.Impulse);

                // Pro-force actions
                ball.transform.parent = null;
                holdingBall = false;

                // Reset mechanics tracking state
                currentChargeAction = ChargeAction.None;
                if (lineRenderer != null)
                {
                    lineRenderer.enabled = false;
                }
            }
        }
    }

    private void HandleNotHoldingBallActions()
    {
        if (controls == null) return;

        // Safety cleanup if ball was stripped or dropped while mid-charge loop
        if (currentChargeAction != ChargeAction.None)
        {
            currentChargeAction = ChargeAction.None;
            if (lineRenderer != null) lineRenderer.enabled = false;
        }

        // Block when not holding ball
        if (controls.Player.Pass.IsPressed())
        {
            Debug.Log("Blocking");
            if (BlockHitbox != null) BlockHitbox.SetActive(true);
        }
        else if (controls.Player.Shoot.IsPressed())
        {
            if (CrossHitbox != null) CrossHitbox.SetActive(true);
            Debug.Log("Crossing");
        }
        else if (controls.Player.LobPass.IsPressed())
        {
            Debug.Log("No Ball To Lob Pass2");
        }
        else
        {
            if (BlockHitbox != null) BlockHitbox.SetActive(false);
            if (CrossHitbox != null) CrossHitbox.SetActive(false);
        }
    }

    private void DrawTrajectory(Vector3 forceVector, float mass)
    {
        if (lineRenderer == null || Hand == null) return;

        lineRenderer.enabled = true;
        lineRenderer.positionCount = trajectoryResolution;

        Vector3 startPosition = Hand.transform.position;
        // Initial launch velocity derivation for Impulse forces: V = F / m
        Vector3 initialVelocity = forceVector / mass; 

        for (int i = 0; i < trajectoryResolution; i++)
        {
            float simTime = i * trajectoryTimeStep;
            // Standard kinematic path mapping: P = P0 + V0*t + 0.5*g*t^2
            Vector3 calculatedPoint = startPosition + initialVelocity * simTime + 0.5f * Physics.gravity * (simTime * simTime);
            
            lineRenderer.SetPosition(i, calculatedPoint);
        }
    }
}