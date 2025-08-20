using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.Tilemaps;

[CustomEditor(typeof(DesertTile))]
[CanEditMultipleObjects]
public class DesertTileEditor : RuleTileEditor
{
    public Texture2D wall;
    public Texture2D water;
    public Texture2D tree;
    public Texture2D terrain;
    public override void RuleOnGUI(Rect rect, Vector3Int position, int neighbor)
    {
        switch (neighbor)
        {
            case 3:
                GUI.DrawTexture(rect, wall);
                return;
            case 4:
                GUI.DrawTexture(rect, water);
                return;
            case 5:
                GUI.DrawTexture(rect, tree);
                return;
            case 6:
                GUI.DrawTexture(rect, terrain);
                return;
        }

        base.RuleOnGUI(rect, position, neighbor);
    }
}
