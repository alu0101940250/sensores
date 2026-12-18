using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PhoneCharacterController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float deadZone = 0.1f;
    public float gravity = -9.81f;

    [Header("Compass")]
    public float rotationSpeed = 5f;

    [Header("GPS")]
    public bool useGPS = true;
    public double minLatitude = 28.4810;
    public double maxLatitude = 28.4835;
    public double minLongitude = -16.3225;
    public double maxLongitude = -16.3200;
    public float secondsOutToDie = 3f;

    [Header("Jump")]
    public float jumpThreshold = 1.5f;
    public float jumpCooldown = 0.8f;

    private Animator animator;
    private Accelerometer accelerometer;
    private UnityEngine.CharacterController characterController;

    private float verticalVelocity;
    private float outOfBoundsTimer;
    private float lastJumpTime = -10f;
    private float previousAccelY;

    private bool gpsReady;
    private bool compassReady;
    private bool isDead;

    private bool isInsideBounds;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        characterController = GetComponent<UnityEngine.CharacterController>();

        accelerometer = Accelerometer.current;

        if (accelerometer != null)
            InputSystem.EnableDevice(accelerometer);

        Screen.orientation = ScreenOrientation.LandscapeLeft;

        Input.compass.enabled = true;
        Input.location.Start();

        StartCoroutine(InitializeGPS());
    }

    IEnumerator InitializeGPS()
    {
        int waitTime = 20;

        while (Input.location.status == LocationServiceStatus.Initializing && waitTime > 0)
        {
            yield return new WaitForSeconds(1);
            waitTime--;
        }

        if (Input.location.status == LocationServiceStatus.Running)
        {
            gpsReady = true;
            compassReady = true;
        }
        else
        {
            gpsReady = false;
            compassReady = false;
        }
    }

    void Update()
    {
        if (animator == null || characterController == null)
            return;

        if (compassReady)
        {
            float heading = Input.compass.trueHeading;

            Quaternion targetRotation =
                Quaternion.Euler(0f, -heading, 0f);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (useGPS)
        {
            if (!gpsReady)
                return;

            isInsideBounds = IsInsideGPSBounds();

            if (!isInsideBounds)
            {
                outOfBoundsTimer += Time.deltaTime;

                animator.SetFloat("InputX", 0f);
                animator.SetFloat("InputY", 0f);

                if (!isDead && outOfBoundsTimer >= secondsOutToDie)
                {
                    isDead = true;
                    animator.SetBool("IsDead", true);
                }

                return;
            }

            if (isDead)
            {
                isDead = false;
                animator.SetBool("IsDead", false);
            }

            outOfBoundsTimer = 0f;
        }

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            animator.SetTrigger("Attack");
        }

        if (accelerometer == null)
            return;

        Vector3 acceleration = accelerometer.acceleration.ReadValue();

        float deltaY = acceleration.y - previousAccelY;
        previousAccelY = acceleration.y;

        if (deltaY > jumpThreshold &&
            Time.time - lastJumpTime > jumpCooldown)
        {
            lastJumpTime = Time.time;
            animator.SetTrigger("Jump");
        }

        float moveX = acceleration.x;
        float moveZ = -acceleration.z;

        if (Mathf.Abs(moveX) < deadZone)
            moveX = 0f;

        if (Mathf.Abs(moveZ) < deadZone)
            moveZ = 0f;

        moveX = Mathf.Clamp(moveX, -1f, 1f);
        moveZ = Mathf.Clamp(moveZ, -1f, 1f);

        Vector3 movement = new Vector3(moveX, 0f, moveZ);

        movement = transform.TransformDirection(movement);

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        movement *= moveSpeed;
        movement.y = verticalVelocity;

        characterController.Move(movement * Time.deltaTime);

        animator.SetFloat("InputX", moveX);
        animator.SetFloat("InputY", moveZ);
    }

    bool IsInsideGPSBounds()
    {
        if (Input.location.status != LocationServiceStatus.Running)
            return false;

        LocationInfo data = Input.location.lastData;

        return data.latitude >= minLatitude &&
               data.latitude <= maxLatitude &&
               data.longitude >= minLongitude &&
               data.longitude <= maxLongitude;
    }

    void OnDestroy()
    {
        if (accelerometer != null && accelerometer.enabled)
            InputSystem.DisableDevice(accelerometer);

        Input.compass.enabled = false;

        if (Input.location.status == LocationServiceStatus.Running)
            Input.location.Stop();
    }
}
