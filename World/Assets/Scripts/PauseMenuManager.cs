using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    private Player Player;
    public static bool isPaused = false;

    [SerializeField] GameObject pauseOverlay;

    [SerializeField] Slider volumeSlider;
    
    void Start()
    {
        if(!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", volumeSlider.value);
            Load();
        } 
        else
        {
            Load();
        }
    }

    public void Pause()
    {
        pauseOverlay.SetActive(true);
        Time.timeScale = 0f;
        Player = FindAnyObjectByType<Player>();
        Player.gameObject.SetActive(false);
        AudioListener.pause = true;
    }
    
    public void Resume()
    {
        pauseOverlay.SetActive(false);
        Time.timeScale = 1f;
        Player.gameObject.SetActive(true);
        AudioListener.pause = false;
    }

    public void Home()
    {
        Time.timeScale = 1f;
        Destroy(GameMaster.Instance.gameObject);
        SceneManager.LoadScene("MainMenu");
        AudioListener.pause = false;
    }

    public void Restart()
    {
        pauseOverlay.SetActive(false);
        Time.timeScale = 1f;
        GameMaster.Instance.SceneReset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        AudioListener.pause = false;
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void ChangeVolume()
    {
        AudioListener.volume = volumeSlider.value;
        Save();
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("musicVolume", volumeSlider.value);
    }

    private void Load()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("musicVolume");
    }
}
