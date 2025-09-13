using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    public Outline outline; // Reference to the Outline script
    public float interactRange = 2f;
    public string sceneToLoad = "BossScene";

    private Transform player;
    private bool isPlayerNear = false;

    public float cooldownTime = 1f;
    private float lastInteractTime = -Mathf.Infinity;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (outline != null)
            outline.enabled = false;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        bool wasPlayerNear = isPlayerNear;
        isPlayerNear = distance <= interactRange;

        if (isPlayerNear && !wasPlayerNear)
        {
            if (outline != null)
                outline.enabled = true;
        }
        else if (!isPlayerNear && wasPlayerNear)
        {
            if (outline != null)
                outline.enabled = false;
        }

        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (Time.time >= lastInteractTime + cooldownTime)
            {
                lastInteractTime = Time.time;
                StartCoroutine(LoadSceneWithTransition());
            }
        }
    }

    private IEnumerator LoadSceneWithTransition()
    {
        Debug.Log("Loading scene: " + sceneToLoad);
        
        // Optional: add transition animation/sound here
        yield return new WaitForSeconds(0.5f); // delay for effect

        SceneManager.LoadScene(sceneToLoad);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}