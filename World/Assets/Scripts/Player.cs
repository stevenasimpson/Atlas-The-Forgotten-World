using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Player-specific logic, including interaction with objects.
/// Inherits movement and animation from CharacterControl.
/// </summary>
public class Player : CharacterControl
{
    private GameMaster gm; // Reference to GameMaster
    private InventorySystem inventory; // Player's inventory system
    private InteractPrompt prompt; // UI prompt for interactions
    private GameObject interactable; // Stores the object the player can interact with

    /// <summary>
    /// Initializes GameMaster, inventory, and UI prompt.
    /// </summary>
    protected override void Start()
    {
        base.Start(); // Calls base class Start() to initialize animation

        if (GameMaster.Instance != null)
        {
            gm = GameMaster.Instance;
            inventory = gm.HasInventory();
            prompt = gm.Prompt;
        }
    }

    /// <summary>
    /// Handles player movement and interaction input.
    /// </summary>
    protected override void Update()
    {
        base.Update(); // Calls movement logic

        if (Input.GetKeyDown(KeyCode.E)) // "E" key for interactions
        {
            Interact();
        }
    }

    /// <summary>
    /// Handles player interactions with objects.
    /// </summary>
    private void Interact()
    {
        if (interactable == null) return;

        if (interactable.CompareTag("Item")) { PickupItem(); return; }
        if (interactable.CompareTag("Obstacle")) { SolveObstacle(); return; }
        if (interactable.CompareTag("Station")) { SolveStation(); return; }
        if (interactable.CompareTag("Exit")) { ExitLevel(); return; }
    }

    /// <summary>
    /// Interacts with a station and spends required resources.
    /// </summary>
    private void SolveStation()
    {
        string[] cost = interactable.GetComponent<Station>().GetCost();
        if (inventory.CheckRequired(cost))
        {
            inventory.RemoveItems(cost);
            inventory.AddItem(interactable.GetComponent<Station>().GetTool());
            gm.Solve(interactable.GetComponent<Station>());
        }
    }

    /// <summary>
    /// Interacts with an obstacle and removes it if conditions are met.
    /// </summary>
    private void SolveObstacle()
    {
        string tool = interactable.GetComponent<Obstacle>().GetTool();
        string[] cost = interactable.GetComponent<Obstacle>().GetCost();
        if (inventory.CheckRequired(tool, cost))
        {

            inventory.RemoveItems(cost);
            gm.Solve(interactable.GetComponent<Obstacle>());
        }
    }

    /// <summary>
    /// Picks up an item and adds it to inventory.
    /// </summary>
    private void PickupItem()
    {
        if (!inventory.AddItem(interactable.GetComponent<Item>()))
        {
            gm.ShowSpeech("I need more bags!");
        }
        else
        {
            SoundManager.instance.PlaySound(Globals.Sound2);
            interactable.GetComponent<Item>().PickUp();
        }
    }

    private void ExitLevel()
    {
        interactable.GetComponent<Exit>().LoadScene();
    }

    // Interaction detection using triggers and collisions
    private void OnTriggerEnter2D(Collider2D trigger)
    {
        if (trigger.gameObject.CompareTag("Item") && interactable == null)
        {
            interactable = trigger.gameObject;
            if (interactable.GetComponent<Item>().itemTag == "Bag")
            {
                prompt.Enable(true);
            }
            else if (inventory.HasSpace())
            {
                prompt.Enable(true);
            }
            else
            {
                prompt.Enable(false);

            }
        }
    }

    private void OnTriggerExit2D(Collider2D trigger)
    {
        if (trigger.gameObject == interactable)
        {
            interactable = null;
            prompt.Disable();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Exit") && interactable == null)
        {
            interactable = collision.gameObject;
            prompt.Enable();
        }
        else if (collision.gameObject.CompareTag("Obstacle") && interactable == null)
        {
            interactable = collision.gameObject;
            if (inventory.CheckRequired(interactable.GetComponent<Obstacle>().CheckCost()))
            {
                prompt.Enable();
            }
            else
            {
                prompt.Enable(false);
            }
        }
        else if (collision.gameObject.CompareTag("Station") && interactable == null)
        {
            interactable = collision.gameObject;
            if (inventory.CheckRequired(interactable.GetComponent<Station>().GetCost()))
            {
                prompt.Enable();
            }
            else
            {
                prompt.Enable(false);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject == interactable)
        {
            interactable = null;
            prompt.Disable();
        }
    }
}
