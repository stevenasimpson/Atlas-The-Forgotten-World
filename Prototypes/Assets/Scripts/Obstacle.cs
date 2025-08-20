using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public string[] cost;
    public string tool;
    public Collider2D collision;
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
        collision.isTrigger = true;
        gameObject.SetActive(false);
    }

    //return required tool
    public string GetTool()
    {
        return tool;
    }


    //return cost required to solve
    public string[] GetCost()
    {
        return cost;
    }


}
