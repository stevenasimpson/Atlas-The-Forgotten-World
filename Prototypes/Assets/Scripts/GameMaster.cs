using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameMaster : MonoBehaviour
{
    [SerializeField]private List<Item> inventory;
    public static GameMaster Instance { get; private set; }
    private int inventorySlotCount = 0;

    private void Awake()
    {
        if (Instance != null) //destroy duplicate instances
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    //if inventory has been set return true
    public InventorySystem HasInventory()
    {
        return transform.Find("UICanvas/Inventory").GetComponent<InventorySystem>();
    }

    public List<Item> GetInventory()
    {
        return inventory;
    }

    public int GetInventorySlotCount()
    {
        return inventorySlotCount;
    }

    public void SetInventorySlotCount(int count)
    {
        inventorySlotCount = count;
    }

    public void SetInventory(List<Item> inv)
    {
        this.inventory = inv;
    }

    public void Solve(Obstacle obstacle)
    {
        obstacle.Solve();
    }

    public void Solve(Station st)
    {
        st.Solve();
    }

    public void PlayerSays(string str)
    {

    }



}
