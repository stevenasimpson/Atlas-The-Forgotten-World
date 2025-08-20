using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEditor.Progress;

public class InventorySystem : MonoBehaviour
{
    private int inventorySlotCount;
    private List<Item> inventory;
    private List<ItemSlot> inventorySlots;
    public ItemSlot slot;
    public float slotOffset;

    public void Start()
    {
        inventory = new List<Item>();
        inventorySlots = new List<ItemSlot>();
        UpdateInventorySlots();

        /*foreach (Transform child in transform)
        {
            inventorySlots.Add(child.GetComponent<ItemSlot>());
            //setInventory(GameMaster.requestInventory());
        }*/
    }

    public List<Item> getInventory()
    {
        return inventory;
    }

    public void setInventory(List<Item> inv)
    {
        foreach (Item item in inv)
        {
            AddItem(item);
        }
    }

    private void OnDestroy()
    {
        GameMaster.Instance.SetInventory(inventory);
    }

    public void UpdateInventory()
    {
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (i < inventory.Count)
            {
                inventorySlots[i].SetItem(inventory[i]);
            }
            else
            {
                inventorySlots[i].SetItem();
            }
        }
    }

    private void AddInventorySlot()
    {
        inventorySlotCount += 1;
        GameMaster.Instance.SetInventorySlotCount(inventorySlotCount);
        UpdateInventorySlots();
    }

    private void UpdateInventorySlots()
    {
        inventorySlotCount = GameMaster.Instance.GetInventorySlotCount();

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
        if (inventory.Count >= inventorySlotCount)
        {
            //GameMaster.playerReport("my inventory is full")
            return false;
        }
        else
        {
            inventory.Add(item);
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

        foreach (var tag in tags)
        {
            var matchingItem = itemsToCheck.FirstOrDefault(item => CheckTag(item, tag));
            if (matchingItem == null) return false;

            itemsToCheck.Remove(matchingItem);
        }

        return true;
    }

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


}
