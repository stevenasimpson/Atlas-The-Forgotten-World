using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Station : MonoBehaviour
{
    public string[] cost;
    public Transform tool;
    private Collider2D collision;
    public Sprite USprite; //unsolved sprite
    public Sprite SSprite; //solved sprite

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
    public Item GetTool()
    {
        return tool.GetComponent<Item>();
    }


    //return cost required to solve
    public string[] GetCost()
    {
        return cost;
    }


}
