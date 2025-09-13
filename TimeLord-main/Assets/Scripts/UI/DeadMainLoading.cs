using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class DeadMainLoading : MonoBehaviour
{
    [SerializeField] private float delay = 3f; // 3 second delay by default
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // Set this in inspector

    private void Start()
    {
        StartCoroutine(LoadMainMenu());
    }

    private IEnumerator LoadMainMenu()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(mainMenuSceneName);
    }
}