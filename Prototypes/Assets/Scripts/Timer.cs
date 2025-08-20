using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 10f;     
    public float timeBonusPerItem = 3f;
    public bool showGUI = false;

    [SerializeField] private Image uiFill;
    [SerializeField] private Text uiText;

    private float Duration;

    void Awake() 
    {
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
        else
        {
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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

    private void UpdateUI()
    {
        uiText.text = Mathf.Max(0, timeRemaining).ToString("F2");
        uiFill.fillAmount = Mathf.InverseLerp(0, Duration, timeRemaining);
    }
}
