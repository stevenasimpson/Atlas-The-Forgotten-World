using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToolBelt : MonoBehaviour
{
    [SerializeField] private Transform toolBeltUI; // Parent for UI slots
    [SerializeField] private GameObject toolSlotPrefab; // Prefab for a single tool slot
    [SerializeField] private Text equippedToolText; // UI Text to show equipped tool
    [SerializeField] private Sprite emptyPickaxeSprite; // Empty slot for Pickaxe
    [SerializeField] private Sprite filledPickaxeSprite; // Filled slot for Pickaxe
    [SerializeField] private Sprite emptyAxeSprite; // Empty slot for Axe
    [SerializeField] private Sprite filledAxeSprite; // Filled slot for Axe
    [SerializeField] private Sprite emptyBowSprite; // Empty slot for Bow
    [SerializeField] private Sprite filledBowSprite; // Filled slot for Bow
    [SerializeField] private Animator animator; // Reference to the Animator for triggering animations

    private string equippedTool; // Currently equipped tool
    private Dictionary<string, string> toolKeyBindings = new Dictionary<string, string>
    {
        { "1", "Pickaxe" }, // Key 1 -> Pickaxe
        { "2", "Axe" },     // Key 2 -> Axe
        { "3", "Bow" }      // Key 3 -> Bow
    };

    private HashSet<string> availableTools = new HashSet<string>(); // Set of available tools
    private Dictionary<string, Image> toolSlotImages = new Dictionary<string, Image>(); // Tool slot images for updating sprites

    private void Start()
    {
        UpdateToolBeltUI(); // Initialize the UI display
        UpdateEquippedToolText(); // Ensure equipped tool text is set
    }

    private void Update()
    {
        HandleToolSelectionInput(); // Check for player input to select tools
    }

    /// <summary>
    /// Equips a specific tool if it is available and triggers the corresponding animation.
    /// </summary>
    public void EquipTool(string tool)
    {
        if (availableTools.Contains(tool))
        {
            equippedTool = tool;
            UpdateEquippedToolText();
            TriggerToolAnimation(tool);
        }
    }

    /// <summary>
    /// Unequips the currently equipped tool.
    /// </summary>
    public void UnequipTool()
    {
        equippedTool = null;
        UpdateEquippedToolText();
        animator.SetTrigger("Idle"); // Revert to idle animation
    }

    /// <summary>
    /// Adds a tool to the toolbelt and updates the UI.
    /// </summary>
    public void AddTool(string tool)
    {
        if (!availableTools.Contains(tool))
        {
            availableTools.Add(tool);
            UpdateToolSlotSprite(tool, true); // Update the toolbelt UI slot to filled
        }
    }

    /// <summary>
    /// Gets the currently equipped tool.
    /// </summary>
    public string GetEquippedTool()
    {
        return equippedTool;
    }

    /// <summary>
    /// Handles tool selection input based on specific key bindings.
    /// </summary>
    private void HandleToolSelectionInput()
    {
        foreach (var keyBinding in toolKeyBindings)
        {
            if (Input.GetKeyDown(keyBinding.Key))
            {
                if (availableTools.Contains(keyBinding.Value))
                {
                    EquipTool(keyBinding.Value); // Equip tool by its type
                }
                break;
            }
        }
    }

    /// <summary>
    /// Updates the ToolBelt UI slots.
    /// </summary>
    private void UpdateToolBeltUI()
    {
        // Clear existing slots
        foreach (Transform child in toolBeltUI)
        {
            Destroy(child.gameObject);
        }

        toolSlotImages.Clear();

        // Create slots for each tool
        foreach (var tool in toolKeyBindings.Values)
        {
            GameObject slot = Instantiate(toolSlotPrefab, toolBeltUI);
            Image slotImage = slot.GetComponent<Image>();

            // Set the initial sprite based on tool availability
            if (availableTools.Contains(tool))
            {
                slotImage.sprite = GetFilledSprite(tool);
            }
            else
            {
                slotImage.sprite = GetEmptySprite(tool);
            }

            toolSlotImages[tool] = slotImage;

            // Add button functionality to equip tool
            Button button = slot.GetComponentInChildren<Button>();
            button.onClick.AddListener(() => EquipTool(tool));
        }
    }

    /// <summary>
    /// Updates the sprite for a specific tool's slot.
    /// </summary>
    private void UpdateToolSlotSprite(string tool, bool isFilled)
    {
        if (toolSlotImages.TryGetValue(tool, out Image slotImage))
        {
            slotImage.sprite = isFilled ? GetFilledSprite(tool) : GetEmptySprite(tool);
        }
    }

    /// <summary>
    /// Updates the equipped tool text.
    /// </summary>
    private void UpdateEquippedToolText()
    {
        equippedToolText.text = equippedTool == null ? "Equipped: None" : $"Equipped: {equippedTool}";
    }

    /// <summary>
    /// Gets the empty sprite for a specific tool.
    /// </summary>
    private Sprite GetEmptySprite(string tool)
    {
        return tool switch
        {
            "Pickaxe" => emptyPickaxeSprite,
            "Axe" => emptyAxeSprite,
            "Bow" => emptyBowSprite,
            _ => null
        };
    }

    /// <summary>
    /// Gets the filled sprite for a specific tool.
    /// </summary>
    private Sprite GetFilledSprite(string tool)
    {
        return tool switch
        {
            "Pickaxe" => filledPickaxeSprite,
            "Axe" => filledAxeSprite,
            "Bow" => filledBowSprite,
            _ => null
        };
    }

    /// <summary>
    /// Triggers the appropriate animation based on the equipped tool.
    /// </summary>
    private void TriggerToolAnimation(string tool)
    {
        switch (tool)
        {
            case "Pickaxe":
                animator.SetTrigger("SwingPickaxe");
                break;
            case "Axe":
                animator.SetTrigger("SwingAxe");
                break;
            case "Bow":
                animator.SetTrigger("ShootBow");
                break;
            default:
                animator.SetTrigger("Idle");
                break;
        }
    }
}
