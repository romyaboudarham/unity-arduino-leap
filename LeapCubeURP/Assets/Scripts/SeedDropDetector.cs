using UnityEngine;
using Leap.PhysicalHands;

public class SeedDropDetector : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 seedOGPosition;
    private Vector3 seedOGRotation;
    private bool wasGrabbedLastFrame = false;
    private bool isInsideDirt = false;
    public AudioSource seedPlantedAudio;
    public AudioSource seedDroppedAudio;
    public GameObject wateringCan;
    private GameObject dirtZone;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        seedOGPosition = transform.position;
        seedOGRotation = transform.rotation.eulerAngles;
    }

    private void Update()
    {
        bool isGrabbed = GrabHelper.Instance.IsObjectGrabbed(rb, out _);

        // Detect the moment it's released
        if (wasGrabbedLastFrame && !isGrabbed)
        {
            if (isInsideDirt && dirtZone != null)
            {
                Debug.Log("Seed planted in dirt!");
                if (seedPlantedAudio != null)
                {
                    seedPlantedAudio.Play();
                }
                gameObject.SetActive(false); // disable seed
                dirtZone.SetActive(false);
                wateringCan.SetActive(true);
            }
            else
            {
                Debug.Log("Seed dropped outside of dirt.");
                if (seedDroppedAudio != null)
                {
                    seedDroppedAudio.Play();
                }
                transform.position = seedOGPosition; // Reset seed position
                transform.rotation = Quaternion.Euler(seedOGRotation); // Reset seed rotation
            }
        }

        wasGrabbedLastFrame = isGrabbed;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other);
        if (other.CompareTag("Dirt"))
        {
            isInsideDirt = true;
            dirtZone = other.gameObject; // Store the dirt zone reference
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Dirt"))
        {
            isInsideDirt = false;
            dirtZone = null;
        }
    }
}
