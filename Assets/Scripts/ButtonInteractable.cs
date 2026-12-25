using UnityEngine;

public class ButtonInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Door door;

    public virtual void Interact()
    {
        if (door == null) return;

        door.OpenDoor();
    }
}