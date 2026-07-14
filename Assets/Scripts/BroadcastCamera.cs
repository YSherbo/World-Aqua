using UnityEngine;

[RequireComponent(typeof(Camera))]
public class BroadcastCamera : MonoBehaviour
{
    [Header("Match Tracking")]
    [Tooltip("Assign the Water Polo Ball here")]
    public Transform ballTarget;
    [Tooltip("Keeps the camera from centering the ball at the absolute bottom of the screen")]
    public Vector3 lookOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Broadcast Rail (Z-Axis Sideline)")]
    [Tooltip("How high in the stands the camera sits")]
    public float cameraHeight = 14f;
    [Tooltip("The X-axis distance from the center of the pool. Use a positive number based on your image.")]
    public float sidelineX = 22f;
    
    [Tooltip("Left penalty area boundary. Stops the camera sliding so it pans to the goal instead.")]
    public float limitZ_Left = -14f; 
    [Tooltip("Right penalty area boundary.")]
    public float limitZ_Right = 14f; 

    [Header("EA FC Lens & Zoom (X-Axis Depth)")]
    [Tooltip("FOV when the action is on the near sideline")]
    public float nearFOV = 48f;
    [Tooltip("FOV when the action is on the far sideline (zooms in to maintain player scale)")]
    public float farFOV = 28f;
    [Tooltip("The total width of the pool (X-axis) to calculate the zoom ratio")]
    public float poolWidthDepth = 30f;

    [Header("Rig Weight & Damping")]
    [Tooltip("Higher = more classic EA FC camera lag/delay when sprinting")]
    public float positionSmoothTime = 0.8f;
    [Tooltip("Higher = smoother, slower panning")]
    public float rotationSmoothTime = 0.25f;
    [Tooltip("How smoothly the lens zooms in and out")]
    public float fovSmoothTime = 0.4f;

    private Camera cam;
    private Vector3 moveVelocity;
    private float fovVelocity;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (ballTarget == null) return;

        HandleTeleBroadcastRail();
        HandleDynamicLensZoom();
    }

    private void HandleTeleBroadcastRail()
    {
        // 1. EA FC Rail Logic: Move left/right along the Z-axis, clamped near the goals.
        float targetZ = Mathf.Clamp(ballTarget.position.z, limitZ_Left, limitZ_Right);
        Vector3 targetRigPosition = new Vector3(sidelineX, cameraHeight, targetZ);

        // 2. Smoothly glide the physical camera rig
        transform.position = Vector3.SmoothDamp(transform.position, targetRigPosition, ref moveVelocity, positionSmoothTime);

        // 3. Pan the camera head to focus on the ball (+ offset)
        Vector3 focusPoint = ballTarget.position + lookOffset;
        Quaternion targetRotation = Quaternion.LookRotation(focusPoint - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime / rotationSmoothTime);
    }

    private void HandleDynamicLensZoom()
    {
        // 1. Calculate the ball's depth across the pool (X-axis distance from camera)
        float depth = Mathf.Abs(ballTarget.position.x - transform.position.x);

        // 2. Map the depth to a 0.0 to 1.0 ratio
        float zoomRatio = Mathf.Clamp01(depth / poolWidthDepth);

        // 3. Interpolate between the wide and tight FOVs
        float targetFOV = Mathf.Lerp(nearFOV, farFOV, zoomRatio);

        // 4. Smoothly pull the focus/zoom
        cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, targetFOV, ref fovVelocity, fovSmoothTime);
    }
}