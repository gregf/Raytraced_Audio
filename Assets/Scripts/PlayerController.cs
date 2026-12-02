using UnityEngine;

/// <summary>
/// Handles player movement using CharacterController and triggers footstep audio via RaytracedAudio.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // Reference to MouseLook script for camera orientation
    [Header("Movement Settings")]
    [SerializeField] private MouseLook mouseLook;
    // Walking speed in meters per second
    [SerializeField] private float moveSpeed = 5f;
    // Downward acceleration to simulate gravity
    [SerializeField] private float gravity = -9.81f;

    // Reference to RaytracedAudio component for footstep sounds
    [Header("Footsteps")]
    [Tooltip("Your RaytracedAudio component on SoundSource")]
    [SerializeField] private RaytracedAudio raytracedAudio;
    // Distance in meters the player must move before next footstep plays
    [Tooltip("How many meters between each footstep")]
    [SerializeField] private float stepDistance = 1.8f;

    // Cached CharacterController for handling movement
    private CharacterController _controller;
    // Current vertical velocity (for gravity)
    private Vector3 _velocity;

    // Tracks position for distance-based footstep logic
    private Vector3 _lastPosition;
    private float   _distanceSinceLastStep;
    private bool    _wasMoving;

    /// <summary>
    /// Initializes references before the first frame.
    /// </summary>
    private void Awake()
    {
        // Cache the CharacterController component
        _controller = GetComponent<CharacterController>();
    }

    /// <summary>
    /// Sets up initial state for footstep tracking.
    /// </summary>
    private void Start()
    {
        // Initialize tracking with current position
        _lastPosition = transform.position;
        _distanceSinceLastStep = 0f;
    }

    /// <summary>
    /// Called once per frame to handle movement and footstep triggering.
    /// </summary>
    private void Update()
    {
        HandleMovement();  // Move the player
        HandleFootsteps(); // Play footsteps when walking
    }

    /// <summary>
    /// Reads input and moves the CharacterController, applying gravity.
    /// </summary>
    private void HandleMovement()
    {
        // Read horizontal (A/D) and vertical (W/S) input axes
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Build movement vector relative to player orientation
        Vector3 move = transform.right * x + transform.forward * z;
        move *= moveSpeed;

        // If grounded and moving downward, apply slight downward force
        if (_controller.isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;

        // Apply gravity over time
        _velocity.y += gravity * Time.deltaTime;

        // Move the CharacterController by combined horizontal and vertical velocity
        _controller.Move((move + _velocity) * Time.deltaTime);
    }

    /// <summary>
    /// Tracks distance traveled to trigger footstep audio appropriately.
    /// </summary>
    private void HandleFootsteps()
    {
        // If not grounded, reset movement tracking
        if (!_controller.isGrounded)
        {
            _wasMoving = false;
            _lastPosition = transform.position;
            return;
        }

        // Determine if player is currently giving movement input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        bool isMoving = Mathf.Abs(x) > 0.01f || Mathf.Abs(z) > 0.01f;

        // On start of movement, play initial footstep immediately
        if (isMoving && !_wasMoving)
        {
            raytracedAudio?.StartPlayback();
            _distanceSinceLastStep = 0f;
        }

        // While moving, accumulate distance and play footsteps at intervals
        if (isMoving)
        {
            float delta = Vector3.Distance(transform.position, _lastPosition);
            _distanceSinceLastStep += delta;

            // If enough distance covered, trigger next footstep
            if (_distanceSinceLastStep >= stepDistance)
            {
                _distanceSinceLastStep -= stepDistance;
                raytracedAudio?.StartPlayback();
            }
        }

        // Update state for next frame
        _wasMoving = isMoving;
        _lastPosition = transform.position;
    }
}