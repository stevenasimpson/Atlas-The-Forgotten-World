using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractPrompt : MonoBehaviour
{
    private new bool enabled = false;
    private Player player;

    private void Start()
    {
        player = FindAnyObjectByType<Player>();
    }

    public void Enable()
    {
        enabled = true;
        this.gameObject.SetActive(true);
    }
    private void Update()
    {
        Vector3 pos = player.transform.position;
        Vector3 offset = new Vector3(0.5f, 0.5f, 2);
        
        pos.x = pos.x + offset.x;
        pos.y = pos.y + offset.y;
        pos.z = pos.z + offset.z;
        this.transform.position = pos;
        if (enabled) { Enable(); } else {Disable(); }
    }

    public void Disable()
    {
        enabled = false;
        this.gameObject.SetActive(false);
    }
}
