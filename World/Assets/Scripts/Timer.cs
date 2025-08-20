using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] public float timeRemaining;  
    [SerializeField] public float timeBonusPerItem;
    public bool showGUI;

    [SerializeField] private Image uiFill;
    [SerializeField] private Text uiText;

    private float Duration;

    private bool hasLoadedScene = false;


    void Awake()
{
    string currentScene = SceneManager.GetActiveScene().name;
    
    if (currentScene=="MainMenu"|| currentScene=="Loss"||currentScene=="Victory"||currentScene=="StoryTelling")
    {
        Destroy(gameObject);  
        return;
    }

    showGUI = true;
}

    void Start() 
    {
        hasLoadedScene = false;
        timeRemaining =200f;
        string currentScene = SceneManager.GetActiveScene().name;
        
        if(currentScene=="AlphaLevel"){
            SoundManager.instance.StopBGM();
            SoundManager.instance.PlayBGM(Globals.Scene1BGM);
        }

        if(currentScene=="Cave"){
            SoundManager.instance.StopBGM();
            SoundManager.instance.PlayBGM(Globals.Scene2BGM);
            timeRemaining=300f;
        }

        if(currentScene=="GreenLevel"){
            SoundManager.instance.StopBGM();
            SoundManager.instance.PlayBGM(Globals.Scene3BGM);
            timeRemaining=30f;
        }

        if(currentScene=="DesertLevel"){
            SoundManager.instance.StopBGM();
            SoundManager.instance.PlayBGM(Globals.Scene4BGM);
        }

        Duration = timeRemaining;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime; 
            UpdateUI();
        }
        /*else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }*/
        else if (!hasLoadedScene)
    {
        hasLoadedScene = true;
       /*timeRemaining = 60f;*/
        UpdateUI();
        SceneManager.LoadScene("Loss");
    }

    }

    private void OnGUI()
    {
        if(showGUI)
        {
            GUI.skin.label.fontSize = 40;
            GUI.Label(new Rect(10, 10, 800, 80), "Time Remaining: " + Mathf.Max(0, timeRemaining).ToString("F2"));
        }
    }

    public void AddBonus()
    {
        //Debug.Log("AddBonus called");
        timeRemaining += timeBonusPerItem;
        //Debug.Log("New timeRemaining: " + timeRemaining);
        UpdateUI();
    }

    public void UpdateUI()
    {
        //uiText.text = Mathf.Max(0, timeRemaining).ToString("F2");
        int minutes = Mathf.FloorToInt(timeRemaining / 60F);
        int seconds = Mathf.FloorToInt(timeRemaining % 60F);
        uiText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
        uiFill.fillAmount = Mathf.InverseLerp(0, Duration, timeRemaining);
    }
}
