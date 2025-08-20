using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{

    public static SoundManager instance;
    private AudioSource audioSource;

    private Dictionary<string, AudioClip> dictAudio;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(instance.gameObject);
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        audioSource = GetComponent<AudioSource>();
        SoundManager.instance.StopBGM();
        dictAudio = new Dictionary<string, AudioClip>();
    }


    // Start is called before the first frame update
    void Start()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.GetComponent<AudioSource>();
        }
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "AlphaLevel")
        {
            SoundManager.instance.StopBGM();
            SoundManager.instance.PlayBGM(Globals.Scene1BGM);
        }

        if (currentScene == "Cave")
        {
            SoundManager.instance.StopBGM();
            SoundManager.instance.PlayBGM(Globals.Scene2BGM);
        }

        if (currentScene == "GreenLevel")
        {
            SoundManager.instance.StopBGM();
            SoundManager.instance.PlayBGM(Globals.Scene3BGM);
        }

        if (currentScene == "DesertLevel")
        {
            SoundManager.instance.StopBGM();
            SoundManager.instance.PlayBGM(Globals.Scene4BGM);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public AudioClip LoadAudio(string path)
    {
        AudioClip clip = (AudioClip)Resources.Load(path);
        if (clip == null)
            Debug.LogError("Audio file not found at path: " + path);
        return clip;
    }


    public AudioClip GetAudio(string path)
    {
        if (!dictAudio.ContainsKey(path))
            dictAudio[path] = LoadAudio(path);

        return dictAudio[path];
    }

    /*public void PlayBGM(string name, float volume = 1.0f)
{
    AudioClip clip = GetAudio(name);
    if (clip == null)
    {
        Debug.LogError("BGM audio not found: " + name);
        return;
    }

    audioSource.Stop();
    audioSource.clip = clip;
    audioSource.volume = volume;
    audioSource.Play();
    Debug.Log("Playing BGM: " + name);
}*/

    public void PlayBGM(string name, float volume = 1.0f)
    {
        AudioClip clip = GetAudio(name);
        if (clip == null)
        {
            Debug.LogError("BGM audio not found: " + name);
            return;
        }

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.loop = true;  // loop
        audioSource.Play();
        //Debug.Log("Playing BGM: " + name);
    }



    public void StopBGM()
    {
        audioSource.Stop();
    }

    public void PlaySound(string path, float volume = 1.0f)
    {
        this.audioSource.PlayOneShot(GetAudio(path), volume);
        //this.audioSource.volume=volume;
    }

    public void PlaySound(AudioSource audioSource, string path, float volume = 1.0f)
    {
        audioSource.PlayOneShot(GetAudio(path), volume);
        //this.audioSource.volume=volume;
    }
}
