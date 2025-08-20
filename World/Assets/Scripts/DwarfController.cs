using UnityEngine;

/// <summary>
/// Dwarf character that shares movement logic with Player.
/// </summary>
public class DwarfControl : CharacterControl
{
    /// <summary>
    /// Calls the base movement logic.
    /// Can be extended for unique Dwarf behaviors in the future.
    /// </summary>
    protected override void Update()
    {
        base.Update(); // Call movement logic
        // Additional Dwarf-Specific Logic (if needed)
    }
}
