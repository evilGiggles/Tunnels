using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    public GameObject door; // Assign in Inspector
    private bool playerInRange = false;
    private bool isOpen = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!isOpen)
                OpenDoor();
            else
                CloseDoor();
        }
    }

    void OpenDoor()
    {
        // Example: rotate door open
        door.transform.rotation = Quaternion.Euler(0, 90, 0);
        isOpen = true;
    }

    void CloseDoor()
    {
        // Example: rotate door closed
        door.transform.rotation = Quaternion.Euler(0, 0, 0);
        isOpen = false;
    }
}