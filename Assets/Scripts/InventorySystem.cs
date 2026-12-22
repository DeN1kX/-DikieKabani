using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Runtime.CompilerServices;


public class InventorySystem : MonoBehaviour
{
    public List<Item> inventory = new List<Item>();
    [SerializeField] private TMP_Text inventoryCellText1;
    [SerializeField] private TMP_Text inventoryCellText2;
    [SerializeField] private TMP_Text inventoryCellText3;
    
    public void AddNewItem(Item item)
    {
        Debug.Log(item + " добавлен в инвентарь");

        for (int i = 0; inventory.Count > i; i++) //система стаков предметов
        {
            if (item.itemId == inventory[i].itemId)
            {
                inventory[i].itemAmount +=1;
                return;
            }
            
        }

        inventory.Add(item);
        
    }

    
}
