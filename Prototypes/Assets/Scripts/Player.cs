using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    private GameMaster gm;
    public float speed;
    public InventorySystem inventory;
    public InteractPrompt prompt; // UI element to display the prompt
    private GameObject interactable;

    private Item nearbyItem; // Store the nearby item reference

    void Start()
    {
        if (GameMaster.Instance != null)
        {
            gm = GameMaster.Instance;
            inventory = GameMaster.Instance.HasInventory();
            prompt = gm.GetComponentInChildren<InteractPrompt>();
            //timer = GameMaster.Instance.HasTimer();
        }
    }

    private void Update()
    {
        if (prompt == null) { prompt = gm.GetComponentInChildren<InteractPrompt>(); }
        Move();
        if (Input.GetKeyDown(KeyCode.E)) { Interact(); }

    }

    private void Move()
    {
        // Movement logic
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(Vector3.up * v * speed * Time.deltaTime);
        transform.Translate(Vector3.right * h * speed * Time.deltaTime);
    }

    private void Interact()
    {
        if (interactable == null) { return; }
        if (interactable.CompareTag("Item")) { PickupItem(); return; }
        if (interactable.CompareTag("Obstacle")) { SolveObstacle(); return; }
        if (interactable.CompareTag("Station")) { SolveStation(); return; }
    }

    private void SolveStation()
    {
        string[] cost = interactable.GetComponent<Station>().GetCost();
        if (inventory.CheckRequired(cost))
        {
            gm.Solve(interactable.GetComponent<Station>());
            inventory.RemoveItems(cost);
        }
    }

    //called when the player interacts with an obstacle
    private void SolveObstacle()
    {
        string tool = interactable.GetComponent<Obstacle>().GetTool();
        string[] cost = interactable.GetComponent<Obstacle>().GetCost();
        if (inventory.CheckRequired(tool, cost))
        {
            gm.Solve(interactable.GetComponent<Obstacle>());
            inventory.RemoveItems(cost);
        }
    }

    //called when the player interacts with an item
    private void PickupItem()
    {
        if (!inventory.AddItem(interactable.GetComponent<Item>()))
        {
            gm.PlayerSays("I don't have room for that!");
        }
        else
        {
            interactable.gameObject.SetActive(false);
        }
    }


    //on collision enter we set the trigger to interactable and enable prompt
    private void OnTriggerEnter2D(Collider2D trigger)
    {
        if (trigger.gameObject.CompareTag("Item"))
        {
            interactable = trigger.gameObject;
            prompt.Enable();
        }
    }

    //on trigger exit we reset interactable and disable prompt
    private void OnTriggerExit2D(Collider2D trigger)
    {
        interactable = null;
        prompt.Disable();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Exit") || collision.gameObject.CompareTag("Station"))
        {
            interactable = collision.gameObject;
            prompt.Enable();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        interactable = null;
        prompt.Disable();
    }
}
