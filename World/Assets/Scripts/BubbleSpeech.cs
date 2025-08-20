using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BubbleSpeech : MonoBehaviour
{
    [SerializeField] private GameObject speechBubblePrefab; // Prefab for speech bubble
    [SerializeField] private Transform player; // Reference to the player
    [SerializeField] private float displayTime = 2f; // Time to show the bubble

    private GameObject speechBubbleInstance;
    private Image speechImage; // Image inside the speech bubble
    private Coroutine speechCoroutine;

    private HashSet<string> playerSpriteNames = new HashSet<string>(); // Tracks owned sprite names

    /// <summary>
    /// Initializes the speech bubble instance and deactivates it at the start.
    /// </summary>
    private void Start()
    {
        speechBubbleInstance = Instantiate(speechBubblePrefab, transform);
        speechImage = speechBubbleInstance.GetComponentInChildren<Image>(); // Get the image component
        speechBubbleInstance.SetActive(false);
    }

    /// <summary>
    /// Displays a speech bubble with a given sprite above the player.
    /// If the player already has the sprite, the bubble is not shown.
    /// </summary>
    /// <param name="sprite">The sprite to display inside the bubble.</param>
    public void ShowSpeech(Sprite sprite)
    {
        if (sprite == null || HasSprite(sprite)) return; // Don't display if sprite is null or already owned

        if (speechCoroutine != null)
            StopCoroutine(speechCoroutine);

        speechImage.sprite = sprite;
        speechImage.enabled = true;
        speechBubbleInstance.transform.position = player.position + new Vector3(1f, 2f, 0f);
        speechBubbleInstance.SetActive(true);

        speechCoroutine = StartCoroutine(HideSpeechAfterTime());

        // Mark this sprite as "owned" by storing its name
        playerSpriteNames.Add(sprite.name);
    }

    /// <summary>
    /// Checks if the player already has the given sprite.
    /// </summary>
    /// <param name="sprite">The sprite to check.</param>
    /// <returns>True if the player already has the sprite, false otherwise.</returns>
    private bool HasSprite(Sprite sprite)
    {
        return playerSpriteNames.Contains(sprite.name);
    }

    /// <summary>
    /// Hides the speech bubble after a set duration.
    /// </summary>
    private IEnumerator HideSpeechAfterTime()
    {
        yield return new WaitForSeconds(displayTime);
        speechBubbleInstance.SetActive(false);
    }
}
