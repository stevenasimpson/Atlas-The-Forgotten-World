using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class InventorySystem : MonoBehaviour
{
    private int inventorySlotCount; // max inventory size
    private List<Item> inventory; //actual inventory
    private List<ItemSlot> inventorySlots; // reference to ui items
    public ItemSlot slot; //inventory slot prefab
    public float slotOffset; // ui reference

    public void Start()
    {
        inventory = GameMaster.Instance.GetInventory();
        inventorySlots = new List<ItemSlot>();
        UpdateInventorySlots();

        /*foreach (Transform child in transform)
        {
            inventorySlots.Add(child.GetComponent<ItemSlot>());
            //setInventory(GameMaster.requestInventory());
        }*/
    }

    public void Update()
    {
        UIUpdate();
    }

    private void UIUpdate()
    {
       /* int yOffset = Camera.main.pixelHeight;
        yOffset = Mathf.FloorToInt((yOffset * 0.8f) / 2);
        transform.localPosition = new Vector3(transform.localPosition.x, yOffset, transform.localPosition.z);
    */
        }

    public List<Item> getInventory()
    {
        return inventory;
    }

    public void setInventory()
    {
        inventory.Clear();
        inventorySlotCount = 0;
        UpdateInventorySlots();
    }

    public void setInventory(List<Item> inv)
    {
        inventory.Clear();
        foreach (Item item in inv)
        {
            AddItem(item);
        }
        inventorySlotCount = GameMaster.Instance.GetInventorySlotCount();
        UpdateInventorySlots();
    }

    public int getInventorySlots()
    {
        return inventorySlotCount;
    }

    public void setInventorySlots(int count)
    {
        inventorySlotCount = count;
    }

    private void OnDestroy()
    {
        GameMaster.Instance.SetInventory(inventory);
    }

    public void UpdateInventory()
    {
        GameMaster.Instance.SetInventory(inventory);
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (i < inventory.Count && inventory[i].itemTag != null)
            {
                inventorySlots[i].SetItem(inventory[i]);
            }
            else
            {
                inventorySlots[i].SetItem();
            }
        }
        UIUpdate();
    }

    private void AddInventorySlot()
    {
        inventorySlotCount += 1;
        //GameMaster.Instance.SetInventorySlotCount(inventorySlotCount);
        UpdateInventorySlots();
    }

    private void UpdateInventorySlots()
    {
        //inventorySlotCount = GameMaster.Instance.GetInventorySlotCount();

        // destroy excess slots
        while (inventorySlots.Count > inventorySlotCount)
        {
            Destroy(inventorySlots[inventorySlots.Count - 1].gameObject);
            inventorySlots.RemoveAt(inventorySlots.Count - 1);
        }

        // add new slots
        while (inventorySlots.Count < inventorySlotCount)
        {
            inventorySlots.Add(Instantiate(slot, transform));
        }

        float pos = -(slotOffset * (inventorySlotCount - 1)) / 2;
        foreach (ItemSlot item in inventorySlots)
        {
            item.transform.localPosition = new Vector3(pos, item.transform.localPosition.y, item.transform.localPosition.z);
            pos += slotOffset;
        }

        UpdateInventory();
    }


    public bool AddItem(Item item)
    {
        if (item.itemTag == "Bag")
        {
            AddInventorySlot();
            return true;
        }
        //if (item.itemTag.Contains("Tool")) { FindAnyObjectByType<ToolBelt>().AddTool(item.itemTag); }
        if (inventory.Count >= inventorySlotCount)
        {
            return false;
        }
        else
        {
            inventory.Add(item);
            //item.transform.SetParent(this.transform);
            UpdateInventory();
            return true;
        }

    }

    public bool RemoveItem(Item item)
    {
        if (inventory.Remove(item))
        {
            UpdateInventory();
            return true;
        }

        return false;
    }

    public bool RemoveItem(string tag)
    {
        var itemToRemove = inventory.FirstOrDefault(item => CheckTag(item, tag));
        if (itemToRemove != null)
        {
            inventory.Remove(itemToRemove);
            Destroy(itemToRemove.gameObject);
            UpdateInventory();
            return true;
        }

        return false;
    }

    public bool RemoveItems(IEnumerable<Item> items)
    {
        if (!HasItems(items)) return false;

        foreach (var item in items)
        {
            inventory.Remove(item);
        }

        UpdateInventory();
        return true;
    }

    //sweeps entire inventory for all items in Item[] before removing
    public bool RemoveItems(IEnumerable<string> tags)
    {
        if (!HasItems(tags)) return false;
        if(tags == null) return false;
        foreach (var tag in tags)
        {
            RemoveItem(tag);
        }

        return true;
    }

    public bool HasItem(Item item) => item != null && inventory.Contains(item);

    public bool HasItem(string tag) => tag != null && inventory.Any(item => CheckTag(item, tag));

    public bool HasItems(IEnumerable<Item> items) => items.All(item => inventory.Contains(item));

    public bool HasItems(IEnumerable<string> tags)
    {
        var itemsToCheck = new List<Item>(inventory);
        if (tags == null) return true;
        foreach (var tag in tags)
        {
            var matchingItem = itemsToCheck.FirstOrDefault(item => CheckTag(item, tag));
            if (matchingItem == null) return false;

            itemsToCheck.Remove(matchingItem);
        }

        return true;
    }

    //this should be the default call made but the others exist in case
    public bool CheckRequired(string tool, string[] cost)
    {
        // Check if the tool exists (if provided) and all items in the cost array exist
        if (!string.IsNullOrEmpty(tool) && !HasItem(tool)) return false;
        return HasItems(cost);
    }

    public bool CheckRequired(IEnumerable<Item> cost) => HasItems(cost);

    public bool CheckRequired(string tag) => HasItem(tag);

    public bool CheckRequired(IEnumerable<string> tags) => HasItems(tags);

    private bool CheckTag(Item item, string tag) => item != null && tag != null && item.itemTag == tag;

    public bool HasSpace()
    {
        if(inventorySlotCount == 0) return false;
        if(inventory.Count == inventorySlotCount) return false;
        return true;
    }


}
