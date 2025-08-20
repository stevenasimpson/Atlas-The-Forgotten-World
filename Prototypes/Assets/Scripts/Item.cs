using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public Sprite sprite;
    public string itemTag;
    public bool isTool;
    public bool isPart;
    public bool onGround;

    public Item()
    {
        this.sprite = null;
        this.itemTag = null;
        this.isPart = false;
        this.isTool = false;
    }

    public Item(Sprite sprite, string itemTag, bool isTool, bool isPart, bool onGround)
    {
        this.sprite = sprite;
        this.itemTag = itemTag;
        this.isTool = isTool;
        this.isPart = isPart;
        this.onGround = onGround;
    }

    private void Start()
    {
        GetComponent<SpriteRenderer>().sprite = sprite;
    }
}
