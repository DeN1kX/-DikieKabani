
using UnityEngine;

public class Item : MonoBehaviour, IInteractable
{   
    [SerializeField] InventorySystem inventory;
    [SerializeField] string itemName;
    public void Interact()
    {
        inventory.AddNewItem(this);
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;
        //Destroy(gameObject);
    }
}
