using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    //Item this slot holds
    public Item Item { get; private set; }
    private GameObject icon;

    private void Start()
    {
        icon = transform.GetChild(0).gameObject;
        icon.GetComponent<Image>().sprite = null;
        icon.SetActive(false);
    }

    //Set held item to given Item and updates image
    public void SetItem(Item item)
    {
        if (item == null)
        {
            SetItem(); // Call the empty version
            return;
        }
        this.Item = item;
        icon.GameObject().GetComponent<Image>().sprite = Item.GetSprite();
        icon.SetActive(true);
    }

    //Sets held item to null and updates image
    public void SetItem()
    { 
        this.Item = null;
        if (icon != null)
        {
            icon.GetComponent<Image>().sprite = null;
            icon.SetActive(false);
        }
    }

}
