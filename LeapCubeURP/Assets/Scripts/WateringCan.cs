using UnityEngine;
using Leap.PhysicalHands;

public class WateringCan : MonoBehaviour
{
    private Rigidbody rb;
    private bool wasGrabbedLastFrame = false;
    private Vector3 canOGPosition;
    private Vector3 canOGRotation;
    public AudioSource waterAudio;
    public AudioSource canDroppedAudio;
    public float rollThreshold = 40f;
    public ParticleSystem waterParticles;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        canOGPosition = transform.position;
        canOGRotation = transform.rotation.eulerAngles;
    }

    private void Update()
    {
        bool isGrabbed = GrabHelper.Instance.IsObjectGrabbed(rb, out _);

        // Detect the moment it's released
        if (wasGrabbedLastFrame && !isGrabbed)
        {
            Debug.Log("Can dropped outside of dirt.");
            if (canDroppedAudio != null)
            {
                canDroppedAudio.Play();
            }
            transform.position = canOGPosition; // Reset can position
            transform.rotation = Quaternion.Euler(canOGRotation); // Reset can rotation
        }

        wasGrabbedLastFrame = isGrabbed;

        // Check if water is being poured
        float initialRoll = canOGRotation.x;
        float currentRoll = transform.rotation.eulerAngles.x;
        float rollDelta = Mathf.DeltaAngle(initialRoll, currentRoll);
        if (rollDelta > rollThreshold)
        {
            Debug.Log("Watering can is being poured.");
            StartPouring();
        }
        else
        {
            StopPouring();
        }
    }

    private void StartPouring()
    {
        if (!waterParticles.isPlaying)
            waterParticles.Play();
    }

    private void StopPouring()
    {
        if (waterParticles.isPlaying)
            waterParticles.Stop();
    }
}
