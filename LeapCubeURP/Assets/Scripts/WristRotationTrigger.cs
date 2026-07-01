using UnityEngine;
using System.IO.Ports;
using Leap.PhysicalHands;

public class WristRotationTrigger : MonoBehaviour
{
    public PhysicalHandsManager handsManager;
    public Transform cubeToRotate;
    public float yawThreshold = 70f;
    public float cubeRotationSpeed = 10f;
    public bool useRightHand = true;
    public string portName = "COM5";
    public int baudRate = 9600;

    private float initialYaw;
    private bool hasInitialized = false;
    private int rotationDirection = 0; // -1 = left, +1 = right, 0 = neutral

    // Arduino communication
    private float totalCubeRotation = 0f; // Track total rotation
    private float lastSentRotation = 0f;
    private float rotationSendThreshold = .5f; // Send every .5 degrees of change

    private SerialPort serialPort;

    void Start()
    {
        serialPort = new SerialPort(portName, baudRate);
        try
        {
            serialPort.Open();
            serialPort.DtrEnable = true; // ?
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Could not open serial port: " + e.Message);
        }
    }

    void Update()
    {
        if (handsManager?.ContactParent == null)
        {
            ResetRotation();
            return;
        }

        var hand = useRightHand ? handsManager.ContactParent.RightHand : handsManager.ContactParent.LeftHand;

        if (hand?.palmBone == null || !hand.palmBone.gameObject.activeInHierarchy)
        {
            ResetRotation();
            return;
        }

        Transform palm = hand.palmBone.transform;

        if (!hasInitialized)
        {
            initialYaw = palm.eulerAngles.y;
            hasInitialized = true;
        }

        float currentYaw = palm.eulerAngles.y;
        float yawDelta = Mathf.DeltaAngle(initialYaw, currentYaw);

        // Only set direction when crossing threshold
        if (rotationDirection == 0)
        {
            if (yawDelta > yawThreshold)
            {
                rotationDirection = 1; // right
            }
            else if (yawDelta < -yawThreshold)
            {
                rotationDirection = -1; // left
            }
        }

        // Rotate based on current direction
        if (rotationDirection == 1)
        {
            cubeToRotate.Rotate(Vector3.down * cubeRotationSpeed * Time.deltaTime);
            totalCubeRotation += cubeRotationSpeed * Time.deltaTime; // Track for Arduino

            // Stop rotating if hand returns to neutral zone
            if (yawDelta < yawThreshold / 2f)
            {
                rotationDirection = 0;
                initialYaw = currentYaw;
            }
        }
        else if (rotationDirection == -1)
        {
            cubeToRotate.Rotate(Vector3.up * cubeRotationSpeed * Time.deltaTime);
            totalCubeRotation -= cubeRotationSpeed * Time.deltaTime; // Track for Arduino

            if (yawDelta > -yawThreshold / 2f)
                {
                    rotationDirection = 0;
                    initialYaw = currentYaw;
                }
        }

        // Send rotation data to Arduino
        SendRotationToArduino();
    }

    private void SendRotationToArduino()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            // Only send if rotation changed significantly
            if (Mathf.Abs(totalCubeRotation - lastSentRotation) > rotationSendThreshold)
            {
                int rotationDegrees = Mathf.RoundToInt(totalCubeRotation);
                try
                {
                    // Clear any pending data first
                    serialPort.DiscardOutBuffer();
                    
                    // Send with timeout protection
                    serialPort.WriteLine(rotationDegrees.ToString());
                    
                    lastSentRotation = totalCubeRotation;
                }
                catch (System.TimeoutException)
                {
                    Debug.LogWarning("Serial write timeout - Arduino may be busy");
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning("Serial error: " + e.Message);
                }
            }
        }
    }

    private void ResetRotation()
    {
        hasInitialized = false;
        initialYaw = 0f;
    }

    void OnApplicationQuit() {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
        }
    }
}
