using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.Tilemaps;

[CustomEditor(typeof(GreenTerrain))]
[CanEditMultipleObjects]
public class TerrainTileEditor : RuleTileEditor
{
    public Texture2D wall;

    public override void RuleOnGUI(Rect rect, Vector3Int position, int neighbor)
    {
        switch (neighbor)
        {
            case 3:
                GUI.DrawTexture(rect, wall);
                return;
        }

        base.RuleOnGUI(rect, position, neighbor);
    }
}
