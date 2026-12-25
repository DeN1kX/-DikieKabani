using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;


public class InventorySystem : MonoBehaviour
{   
    private const int arraySize = 4; 
    public Item[] inventory = new Item[arraySize];
    private int arrayIndexCounter;
    
    [SerializeField] private TMP_Text inventoryCellText1; //ссылки на text 
    [SerializeField] private TMP_Text inventoryCellText2;
    [SerializeField] private TMP_Text inventoryCellText3;
    [SerializeField] private TMP_Text inventoryCellText4;
    [SerializeField] private GameObject inventoryObject;
    
    public void AddNewItem(Item item)
    {
        Debug.Log(item + " добавлен в инвентарь");

        for (int i = 0; inventory.Length > i; i++) //система стаков предметов
        {
            if (inventory[i] != null && item.itemId == inventory[i].itemId)
            {
                inventory[i].itemAmount +=1;
                return;
            }
        }
           if (arrayIndexCounter >= inventory.Length){ //короч если индекс доб. предмета равен или выходт за рамки последней ячейки
               arrayIndexCounter = 0;   //то указатель на ячейку куда надо вставить предмет откатывается к началу
           }
           
           inventory[arrayIndexCounter] = item;
           arrayIndexCounter++;

    }


    public void OnOpenInventory()
    {
       inventoryObject.SetActive(!inventoryObject.activeSelf);
    }


    
    void Update(){
        inventoryCellText1.text = "" + inventory[0];
        inventoryCellText2.text = "" + inventory[1];
        inventoryCellText3.text = "" + inventory[2];
        inventoryCellText4.text = "" + inventory[3];
    }
}