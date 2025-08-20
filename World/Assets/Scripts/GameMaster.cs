using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameMaster : MonoBehaviour
{
    [SerializeField] private List<Item> inventory;
    public static GameMaster Instance { get; private set; }
    public string SceneName;
    private BubbleSpeech bubbleSpeech;
    public InteractPrompt Prompt;

    private int inventorySlotCount = 0;

    private void Awake()
    {
        SceneName = SceneManager.GetActiveScene().name;
        bubbleSpeech = FindAnyObjectByType<BubbleSpeech>();
        Prompt = FindAnyObjectByType<InteractPrompt>();

        if (Instance != null) //destroy duplicate instances
        {
            Instance.SceneName = SceneName;
            Instance.InventoryCheck();
            Instance.GetComponentInChildren<Canvas>().worldCamera = this.GetComponentInChildren<Canvas>().worldCamera;
            //Instance.bubbleSpeech = bubbleSpeech;
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        PlayerPrefs.DeleteAll();
    }

    public void SceneReset()
    {
        //inventorySlotCount = inventory.Count;
        if(this.inventorySlotCount == 0)
        {
            this.GetComponentInChildren<InventorySystem>().setInventory();
            this.GetComponentInChildren<InventorySystem>().setInventorySlots(0);
        } else
        {
            this.GetComponentInChildren<InventorySystem>().setInventory(inventory);
            this.GetComponentInChildren<InventorySystem>().setInventorySlots(inventorySlotCount);
        }

        PlayerPrefs.DeleteKey(SceneName + "DestroyedObjects");
    }

    public void InventoryCheck()
    {
        inventory = this.GetComponentInChildren<InventorySystem>().getInventory();
        inventorySlotCount = this.GetComponentInChildren<InventorySystem>().getInventorySlots();
    }

    public void ShowSpeech(string speech)
    {
        //bubbleSpeech.ShowSpeech(speech);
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
        
        if (obstacle.gameObject.name.Contains("Door")) {
            SoundManager.instance.PlaySound(Globals.DoorOpen);
        }
        if (obstacle.gameObject.name.Contains("Rock")) {
            SoundManager.instance.PlaySound(Globals.RockBreak);
        }
        
    }

    public void Solve(Station st)
    {
        st.Solve();
        SoundManager.instance.PlaySound(Globals.AnvilSound);
    }

    public void PlayerSays(string str)
    {

    }

}
