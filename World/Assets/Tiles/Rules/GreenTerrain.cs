using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu]
public class GreenTerrain : RuleTile<GreenTerrain.Neighbor> {
    public bool customField;

    public class Neighbor : RuleTile.TilingRule.Neighbor {
        public const int Wall = 3;
    }

    public override bool RuleMatch(int neighbor, TileBase tile) {
        switch (neighbor) {
            case Neighbor.Wall: return Check_Wall(tile);
        }
        return base.RuleMatch(neighbor, tile);
    }

    bool Check_Wall(TileBase tile)
    {
        if (tile == null) return false;
        return tile.name.Contains("Wall");
    }
}