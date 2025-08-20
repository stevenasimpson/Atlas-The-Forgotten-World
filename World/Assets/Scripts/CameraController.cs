using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] bool isLevel = false;
    [SerializeField] Player Player = null;
    // Start is called before the first frame update
    void Start()
    {
        Player = FindAnyObjectByType<Player>();
        if (Player != null)
        {
            isLevel = true;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isLevel) { this.transform.position = new Vector3(Player.transform.position.x, Player.transform.position.y, this.transform.position.z); }
    }
}
