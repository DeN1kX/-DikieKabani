using UnityEngine;

public class ClosedDoorsButton : ButtonInteractable
{
    [SerializeField] private int idItemCard;
    [SerializeField] private InventorySystem inventorySystem;
    [SerializeField] private Door targetDoor;
    public void Interact()
    {
        if (targetDoor == null) return;
        for (int i = 0; inventorySystem.inventory.Length > i; i++)
        {
            if (idItemCard == inventorySystem.inventory[i].itemId)
            {

                targetDoor.OpenDoor();
            }
        }
    }
}
