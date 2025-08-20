using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryTellerSceneLoader : MonoBehaviour
{
    void OnEnable()
    {
        SoundManager.instance.StopBGM();
        // Only specifying the sceneName or sceneBuildIndex will load the Scene with the Single mode
        SceneManager.LoadScene("AlphaLevel", LoadSceneMode.Single);
    }
}

