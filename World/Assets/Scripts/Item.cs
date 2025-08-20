using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(DestroyableObject))]
public class Item : MonoBehaviour
{
    private Sprite sprite;
    public string itemTag;

    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>().sprite;
    }

    public Item(Sprite sprite, string itemTag)
    {
        this.sprite = sprite;
        this.itemTag = itemTag;
    }

    public Sprite GetSprite()
    {
        sprite = GetComponent<SpriteRenderer>().sprite;
        return sprite;
    }

    public void PickUp()
    {
        GetComponent<DestroyableObject>().ReportDestruction();
        this.gameObject.SetActive(false);
    }
}
