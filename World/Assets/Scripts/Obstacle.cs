using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DestroyableObject))]
[RequireComponent(typeof(Collider2D))]
public class Obstacle : MonoBehaviour
{
    public string[] cost;
    public string tool;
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
        collision.isTrigger = true;
        gameObject.SetActive(false);
        if (SSprite != null) 
        {
            gameObject.SetActive (true);
            this.GetComponent<SpriteRenderer>().sprite = SSprite;
        }

        GetComponent<DestroyableObject>().ReportDestruction();

    }

    //return required tool
    public string GetTool()
    {
        return tool;
    }

    public string[] GetTools()
    {
        string[] arr = new string[1];
        arr[0] = tool;
        return arr;
    }


    //return cost required to solve
    public string[] GetCost()
    {
        if (cost.Length != 0) return cost; else return null;
    }

    public string[] CheckCost()
    {
        if (cost.Length != 0) return cost; else return GetTools();
    }


}
