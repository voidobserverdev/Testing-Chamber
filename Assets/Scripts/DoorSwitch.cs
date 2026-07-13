using UnityEngine;

public class DoorSwitch : MonoBehaviour, IInteractable
{
    private bool isOpen = false;
    public void Interact()
    {
        isOpen = !isOpen;
        string message = isOpen ? "Door is open!": "Door is closed!";
        Debug.Log(message);
    }
}
