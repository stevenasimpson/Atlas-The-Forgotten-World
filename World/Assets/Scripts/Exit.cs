using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
    public string exitScene;

    public void LoadScene()
    {
        if (!string.IsNullOrEmpty(exitScene))
        {
            SceneManager.LoadScene(exitScene);
        }
        else
        {
            Debug.LogWarning("scene name is not assigned to this object");
        }
    }


}
