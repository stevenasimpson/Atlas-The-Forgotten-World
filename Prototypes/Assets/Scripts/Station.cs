using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.UIElements;
using UnityEngine;

public class Station : MonoBehaviour
{
    public Item[] cost;
    public Item tool;
    public string[] costTag;
    public string toolTag;
    public Collider2D collision;
    public Sprite USprite; //unsolved
    public Sprite SSprite; //solved

    private void Start()
    {
        this.collision = GetComponent<Collider2D>();
    }

    //basic solve
    //turns all collision off
    public void Solve()
    {
        collision.gameObject.tag = "Wall";
    }

    //return required tool
    public string GetTool()
    {
        return toolTag;
    }


    //return cost required to solve
    public string[] GetCost()
    {
        return costTag;
    }


}
