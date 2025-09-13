using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CreditsSceneManager : MonoBehaviour
{
    [Header("Initial Image")]
    public Image initialImage; // The first image to show
    public float initialImageDuration = 3f; // How long to show the first image
    public float fadeDuration = 1f; // Duration of fade in/out effects

    [Header("Main Credits UI")]
    public Image backgroundSolid; // The background image
    public GameObject[] creditTextObjects; // Array of text GameObjects (assign all 4 in inspector)
    public Button backToMenuButton; // The button to return to main menu

    void Start()
    {
        // Ensure the main credits UI is inactive at start
        backgroundSolid.gameObject.SetActive(false);
        foreach (GameObject textObject in creditTextObjects)
        {
            textObject.SetActive(false);
        }
        backToMenuButton.gameObject.SetActive(false);

        // Set initial image to transparent at start
        Color initialColor = initialImage.color;
        initialColor.a = 0f;
        initialImage.color = initialColor;
        initialImage.gameObject.SetActive(true);

        // Start the credits sequence
        StartCoroutine(PlayCreditsSequence());
    }

    IEnumerator PlayCreditsSequence()
    {
        // Fade in initial image
        yield return StartCoroutine(FadeIn(initialImage));
        
        // Wait for the specified duration
        yield return new WaitForSeconds(initialImageDuration);
        
        // Fade out initial image
        yield return StartCoroutine(FadeOut(initialImage));
        
        // Show main credits UI
        backgroundSolid.gameObject.SetActive(true);
        foreach (GameObject textObject in creditTextObjects)
        {
            textObject.SetActive(true);
        }
        backToMenuButton.gameObject.SetActive(true);
        
        // Setup button callback
        backToMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Change to your main menu scene name
    }

    IEnumerator FadeIn(Image image)
    {
        image.gameObject.SetActive(true);
        float elapsed = 0f;
        Color color = image.color;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Clamp01(elapsed / fadeDuration);
            image.color = color;
            yield return null;
        }
    }

    IEnumerator FadeOut(Image image)
    {
        float elapsed = 0f;
        Color color = image.color;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            image.color = color;
            yield return null;
        }
        image.gameObject.SetActive(false);
    }
}