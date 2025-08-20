using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu]
public class DesertTile : RuleTile<DesertTile.Neighbor>
{
    [SerializeField] public bool Solved;

    public class Neighbor : RuleTile.TilingRule.Neighbor
    {
        public const int Wall = 3;
        public const int Water = 4;
        public const int Tree = 5;
        public const int Terrain = 6;
        public const int IsLand = 7;
        public const int Unsolved = 8;
        public const int Solved = 9;
    }

    public bool RuleMatch(int neighbor, DesertTile tile)
    {
        switch (neighbor)
        {
            case Neighbor.Wall: return Check_Wall(tile);
            case Neighbor.Water: return Check_Water(tile);
            case Neighbor.Tree: return Check_Tree(tile);
            case Neighbor.Terrain: return Check_Terrain(tile);
            case Neighbor.IsLand: return Check_Land(tile);
            case Neighbor.Unsolved: return Check_Unsolved(tile);
            case Neighbor.Solved: return Check_Solved(tile);
        }
        return base.RuleMatch(neighbor, tile);
    }

    public override bool RuleMatch(int neighbor, TileBase tile)
    {
        switch (neighbor)
        {
            case Neighbor.Wall: return Check_Wall(tile);
            case Neighbor.Water: return Check_Water(tile);
            //case Neighbor.Tree: return Check_Tree(tile);
            case Neighbor.Terrain: return Check_Terrain(tile);
            case Neighbor.IsLand: return Check_Land(tile);
            //case Neighbor.Obstacle: return Check_Obstacle(tile);
        }
        return base.RuleMatch(neighbor, tile);
    }

    bool Check_Wall(TileBase tile)
    {
        if (tile == null) return false;
        return tile.name.Contains("Wall");
    }

    bool Check_Water(TileBase tile)
    {
        if (tile == null) return false;
        return tile.name.Contains("Water");
    }

    bool Check_Unsolved(DesertTile tile)
    {
        if (tile == null) return false;
        if (tile != this) return false;
        return !tile.Solved;
    }
    bool Check_Solved(DesertTile tile)
    {
        if (tile == null) return false;
        if (tile != this) return false;
        if (tile.Solved) { this.Solved = true; return true; }
        return false;
    }
    bool Check_Tree(DesertTile tile)
    {
        if (tile == null) return false;
        if(tile.name.Contains("Tree")) { return !tile.Solved; }
        return false;
    }
    bool Check_Terrain(TileBase tile)
    {
        if (tile == null) return false;
        return tile.name.Contains("Terrain");
    }
    bool Check_Land(TileBase tile)
    {
        if (tile == null) return false;
        return tile.name.Contains("Terrain") || tile.name.Contains("Wall") || tile.name.Contains("Tree");
    }

    void Set_Solved(bool active)
    {
        Solved = active;
    }
}