using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]

public class InteractPrompt : MonoBehaviour
{
    private new bool enabled = false;
    //private Player player;
    private bool possible = true;

    private void Start()
    {
        //player = FindAnyObjectByType<Player>();
    }

    public void Enable()
    {
        enabled = true;
        this.gameObject.SetActive(true); 
    }

    public void Enable(bool possible)
    {
        enabled = true;
        this.possible = possible;
        this.gameObject.SetActive(true);
    }
    private void Update()
    {
        /*if (player == null)
        {
            player = FindAnyObjectByType<Player>();
        }
        Vector3 pos = player.transform.position;
        Vector3 offset = new Vector3(0.2f, 0.2f, 2);

        pos.x = pos.x + offset.x;
        pos.y = pos.y + offset.y;
        pos.z = pos.z + offset.z;
        this.transform.position = pos;*/
        if (!possible) { this.GetComponent<Image>().color = Color.red; } else {  this.GetComponent <Image>().color = Color.white; }
        if (enabled) { Enable(); } else { Disable(); }
    }

    public void Disable()
    {
        enabled = false;
        possible = true;
        if (this.gameObject == null) { return; }
        this.gameObject.SetActive(false);
    }
}
