using UnityEngine;

public class Item : MonoBehaviour, IInteractable
{   
    [SerializeField] InventorySystem inventory;
    [SerializeField] public string itemName;
    [SerializeField] public int itemAmount;
    [SerializeField] public int maxStackAmount;
    [SerializeField] public int itemId;

    public void Interact()
    {
        inventory.AddNewItem(this);
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;
        
    }
    
    public override string ToString(){
        return $"[{itemName} x{itemAmount}]";
    }
}