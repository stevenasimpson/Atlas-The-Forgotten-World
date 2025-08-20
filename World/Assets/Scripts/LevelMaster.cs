using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelMaster : MonoBehaviour
{

    public Tilemap tilemap;
    public GameObject[] prefabs;
    private string sceneName;
    public HashSet<string> destroyedObjects; // Stores destroyed objects


    // Start is called before the first frame update
    void Start()
    {
        sceneName = GameMaster.Instance.SceneName;
        LoadDestroyedObjects();
        SpawnObjects();
        tilemap.GetComponent<TilemapRenderer>().enabled = false;

    }

    void SpawnObjects()
    {
        BoundsInt bounds = tilemap.cellBounds;
        foreach (var pos in bounds.allPositionsWithin)
        {
            TileBase tile = tilemap.GetTile(pos);
            if (tile == null) continue;

            string objID = GetTileID(pos);
            if (destroyedObjects.Contains(objID)) continue;

            GameObject prefab = GetPrefabForTile(tile.name);
            if (prefab == null) continue;

            GameObject obj = GameObject.Instantiate(prefab, tilemap.GetCellCenterWorld(pos), Quaternion.identity);
            if (obj.GetComponent<DestroyableObject>() != null) obj.GetComponent<DestroyableObject>().SetID(objID);
        }
    }
    GameObject GetPrefabForTile(string tileName)
    {
        for (int i = 0; i < prefabs.Length; i++)
        {
            if (prefabs[i].name == tileName)
                return prefabs[i];
        }
        return null;
    }


    public void MarkObjectDestroyed(string objID)
    {
        destroyedObjects.Add(objID);
        SaveDestroyedObjects();
    }

    void SaveDestroyedObjects()
    {
        PlayerPrefs.SetString(sceneName + "DestroyedObjects", string.Join(",", destroyedObjects));
        PlayerPrefs.Save();
    }

    void LoadDestroyedObjects()
    {

        if (PlayerPrefs.HasKey(sceneName + "DestroyedObjects"))
        {
            string savedData = PlayerPrefs.GetString(sceneName + "DestroyedObjects");
            destroyedObjects = new HashSet<string>(savedData.Split(','));
        } else
        {
            destroyedObjects = new HashSet<string>();
        }
    }

    string GetTileID(Vector3Int pos)
    {
        return pos.x + "." + pos.y;
    }


}
