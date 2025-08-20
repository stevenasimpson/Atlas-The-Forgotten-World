/*using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class MainMenuManager : MonoBehaviour {
   
   public void StartGame () {
      // Load the "Level" scene
      SceneManager.LoadScene("AlphaLevel");   
   }
   
   public void QuitGame() {
      // Quit the application
      Application.Quit();
   }
}*/

using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public Animator animator;

    [SerializeField] Slider volumeSlider;

    void Start()
    {

        SoundManager.instance.PlayBGM(Globals.MainMenuBGM);

        if (animator != null)
        {
            animator.SetBool("FadeIn", true);
            animator.SetBool("FadeOut", false);
        }
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            if (!PlayerPrefs.HasKey("musicVolume"))
            {
                PlayerPrefs.SetFloat("musicVolume", volumeSlider.value);
                Load();
            }
            else
            {
                Load();
            }
        }
    }


    public void StartGame()
    {
        StartCoroutine(StartGameCoroutine());
    }


    private IEnumerator StartGameCoroutine()
    {

        if (animator != null)
        {
            animator.SetBool("FadeOut", true);
            animator.SetBool("FadeIn", false);
        }


        yield return new WaitForSeconds(1);


        SceneManager.LoadScene("StoryTelling");

    }


    public void QuitGame()
    {
        SoundManager.instance.StopBGM();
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