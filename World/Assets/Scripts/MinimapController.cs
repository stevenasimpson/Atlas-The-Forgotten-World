using UnityEngine;
using UnityEngine.SceneManagement;

public class MinimapController : MonoBehaviour
{
    public GameObject minimapCamera; 

    void Start()
    {
        UpdateMinimapVisibility();
        SceneManager.sceneLoaded += OnSceneLoaded; 
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; 
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateMinimapVisibility();
    }

    void UpdateMinimapVisibility()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        bool shouldShow = !(currentScene == "MainMenu" || currentScene == "Loss" || currentScene == "Victory" || currentScene == "StoryTelling");

        gameObject.SetActive(shouldShow);
        if (minimapCamera != null)
        {
            minimapCamera.SetActive(shouldShow); 
        }
    }
}
