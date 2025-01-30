using UnityEngine;
using System.Collections;

public class PaperPlaneController : MonoBehaviour
{
    public float speed = 20f; // Forward speed of the plane
    public float sensitivity = 2f; // Sensitivity for tilt/swipe controls
    public float maxTiltAngle = 30f; // Maximum tilt angle for debugging
    public bool isMobile = false; // Toggle for platform
    public float boostMultiplier = 2.0f; // Speed boost factor
    public float maxFuel = 100f;
    public float fuelConsumptionRate = 30f; // Fuel used per second while boosting
    public float altitudeBoostForce = 10f; // Vertical boost force
    public float pitchAmount = 15f; // Controls forward/backward tilt
    public float boostAcceleration = 5f; // Rate at which speed increases during boost
    public float glideDecelerationRate = 0.5f; // Rate at which speed decreases during glide
    public float altitudeDecayRate = 0.1f; // Rate at which altitude decreases during glide
    public float maxGlideTime = 10f; // Maximum time the plane can glide before descending
    private Transform modelTransform; // Reference to the capsule model
    
    private float originalSpeed;
    public bool isBoosting = false;
    private float horizontalInput;
    private float verticalInput;
    private float currentFuel;
    private float yawAngle = 0f;  // Add this for turning
    public float restartDelay = 2f; // Time to wait before restarting
    private bool hasCrashed = false;
    private Vector3 startPosition;
    private Quaternion startRotation;
    public float launchForceMultiplier = 10f; // Adjust this to control launch speed
    private Vector2 startTouchPosition;
    private Vector2 endTouchPosition;
    private bool isLaunched = false;
    public float maxLaunchSpeed = 50f; // Maximum speed after launch    
    public float minSwipeDistance = 50f; // Minimum swipe distance to register a launch
    public float maxSwipeForce = 100f; // Maximum force applied based on swipe

    [Header("UI References")]
    public UnityEngine.UI.Slider fuelBar; // Drag your UI Slider here in Inspector

    private Rigidbody rb;
    private float glideTimer = 0f;
    private float distanceTraveled = 0f;
    private Vector3 lastPosition;
    public UIManager uiManager;

    public GameObject coinPrefab; // Reference to the coin prefab
    public float coinSpawnInterval = 5f; // Time interval between coin spawns
    public float coinSpawnDistance = 10f; // Distance from the plane to spawn coins
    public float coinSpawnHeight = 2f; // Height at which coins are spawned

    private float coinSpawnTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentFuel = maxFuel;
        originalSpeed = speed;
        modelTransform = transform.GetChild(0);
        startPosition = transform.position;
        startRotation = transform.rotation;
        rb.isKinematic = false;
        lastPosition = transform.position;
        uiManager = FindObjectOfType<UIManager>();
    }

    void Update()
    {
        if (!hasCrashed)
        {
            if (!isLaunched)
            {
                HandleLaunchInput();
            }
            else
            {
                if (isMobile)
                {
                    HandleMobileInput();
                }
                else
                {
                    HandlePCInput();
                }

                MovePlane();
                HandleBoost();
                HandleGlide();
                CalculateDistance();
                HandleCoinSpawning();
            }

            if (fuelBar != null)
            {
                fuelBar.value = currentFuel / maxFuel;
            }
        }
    }

    void HandleLaunchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Debug.Log("Touch Phase: " + touch.phase);

            if (touch.phase == TouchPhase.Began)
            {
                startTouchPosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                endTouchPosition = touch.position;
                Vector2 swipeVector = endTouchPosition - startTouchPosition;

                if (swipeVector.magnitude >= minSwipeDistance)
                {
                    LaunchPlane(swipeVector);
                }
            }
        }
    }

    void LaunchPlane(Vector2 swipeVector)
    {
        Vector2 swipeDirection = swipeVector.normalized;
        float swipeMagnitude = Mathf.Clamp(swipeVector.magnitude, 0, maxSwipeForce);
        Vector3 launchDirection = new Vector3(swipeDirection.x, swipeDirection.y, 0).normalized;
        Vector3 launchForce = launchDirection * (swipeMagnitude / maxSwipeForce) * launchForceMultiplier;

        GetComponent<Rigidbody>().AddForce(launchForce, ForceMode.Impulse);
        isLaunched = true;
        StartCoroutine(IncreaseSpeedToMax());
    }

    IEnumerator IncreaseSpeedToMax()
    {
        while (speed < maxLaunchSpeed)
        {
            speed += Time.deltaTime * 10f; // Adjust this value for how quickly it reaches max speed
            yield return null;
        }
        
    }

    void HandleBoost()
    {
        bool boostInput = Input.GetKey(KeyCode.Space) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Stationary);

        if (boostInput && currentFuel > 0)
        {
            if (!isBoosting)
            {
                Debug.Log("Boost started");
            }
            isBoosting = true;
            speed = Mathf.Min(originalSpeed * boostMultiplier, speed + boostAcceleration * Time.deltaTime);
            rb.AddForce(Vector3.up * altitudeBoostForce, ForceMode.Acceleration);
            currentFuel -= fuelConsumptionRate * Time.deltaTime;
            currentFuel = Mathf.Max(0, currentFuel);
            glideTimer = 0f; // Reset glide timer when boosting
        }
        else
        {
            if (isBoosting)
            {
                Debug.Log("Boost ended");
            }
            isBoosting = false;
        }
    }

    void HandleMobileInput()
    {
        // Simulate tilting using device accelerometer
        horizontalInput = Input.acceleration.x;
        verticalInput = Input.acceleration.y;
    }

    void HandlePCInput()
    {
        // Simulate tilting using keyboard for debugging
        horizontalInput = Input.GetAxis("Horizontal"); // Arrow keys or A/D
        verticalInput = Input.GetAxis("Vertical"); // Arrow keys or W/S
    }

    void MovePlane()
    {
        // Apply movement
        Vector3 forwardMovement = transform.forward * speed * Time.deltaTime;
        Vector3 lateralMovement = new Vector3(horizontalInput, 0, 0) * sensitivity;
        transform.position += forwardMovement + lateralMovement;

        // Calculate rotation angles
        float rollAngle = -maxTiltAngle * +horizontalInput; // Left/Right tilt
        float pitchAngle = pitchAmount; // Base forward tilt
        
        if (isBoosting)
        {
            pitchAngle = 0f; // Negative value to point nose up during boost
        }

        // Apply smooth rotation to the model
        Quaternion targetRotation = Quaternion.Euler(pitchAngle, yawAngle, rollAngle);
        modelTransform.localRotation = Quaternion.Lerp(modelTransform.localRotation, targetRotation, Time.deltaTime * 4f); // Adjusted for paper plane responsiveness
    }

    void HandleGlide()
    {
        if (isLaunched && !isBoosting)
        {
            glideTimer += Time.deltaTime;
            if (glideTimer < maxGlideTime)
            {
                // Gradually decrease speed and altitude
                speed = Mathf.Max(originalSpeed, speed - glideDecelerationRate * Time.deltaTime);
                transform.position -= Vector3.up * altitudeDecayRate * Time.deltaTime;
            }
        }
    }

    void CalculateDistance()
    {
        if (isLaunched)
        {
            distanceTraveled += Vector3.Distance(transform.position, lastPosition);
            lastPosition = transform.position;

            if (uiManager != null)
            {
                uiManager.UpdateScore((int)distanceTraveled);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!hasCrashed && (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Terrain")))
        {
            hasCrashed = true;
            StopPlaneMovement();
            StartCoroutine(RestartAfterDelay());

            if (uiManager != null)
            {
                Debug.Log("Check HighScore");
                uiManager.CheckAndSetHighScore();
            }
        }
    }

    void StopPlaneMovement()
    {
        rb.linearVelocity = Vector3.zero; // Stop all linear movement
        rb.angularVelocity = Vector3.zero; // Stop all rotational movement
        rb.isKinematic = true; // Disable physics interactions
        speed = 0f; // Ensure speed is set to zero
        Debug.Log("Plane has crashed and stopped.");
    }

    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);

        // Reset everything
        transform.position = startPosition;
        transform.rotation = startRotation;
        modelTransform.localRotation = Quaternion.identity;
        currentFuel = maxFuel;
        speed = originalSpeed;
        hasCrashed = false;
        isBoosting = false;
        isLaunched = false;
        glideTimer = 0f;
        rb.isKinematic = false; // Re-enable physics interactions
        Debug.Log("Game restarted.");
        uiManager.RestartGame();
    }

    void HandleCoinSpawning()
    {
        if (isLaunched)
        {
            coinSpawnTimer += Time.deltaTime;
            if (coinSpawnTimer >= coinSpawnInterval)
            {
                SpawnCoin();
                coinSpawnTimer = 0f;
            }
        }
    }

    void SpawnCoin()
    {
        if (coinPrefab != null)
        {
            Vector3 spawnPosition = transform.position + transform.forward * coinSpawnDistance;
            spawnPosition.y += coinSpawnHeight;
            Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("Coin prefab is not assigned.");
        }
    }
}
