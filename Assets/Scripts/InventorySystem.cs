using UnityEngine;
using System.Collections.Generic;


public class InventorySystem : MonoBehaviour
{
    public List<Item> inventory = new List<Item>();
    
    public void AddNewItem(Item item)
    {
        Debug.Log(item + " добавлен в инвентарь");
        inventory.Add(item);
    }

    
}
