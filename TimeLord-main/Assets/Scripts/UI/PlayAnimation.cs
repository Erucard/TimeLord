using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Playables;

public class PlayAnimation : MonoBehaviour
{
    public Animator animator;
    private string shineState = "BG_Shine";
    public List<MMF_Player> buttonsToReset;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play(shineState); // Play once on start
        StartCoroutine(ShineLoop());
    }

    IEnumerator ShineLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(3f, 10f); // Random time between 3 and 10 seconds
            yield return new WaitForSeconds(waitTime);
            animator.Play(shineState, 0, 0f); // Replay from start
        }
    }

    public void RestartAnimation()
    {
        animator = GetComponent<Animator>();
        animator.Play(shineState); // Play once on start
        StartCoroutine(ShineLoop());
        GetComponent<MMF_Player>().PlayFeedbacks();
        ResetButtons();
    }

    private void ResetButtons()
    {
        foreach (var butts in buttonsToReset)
        {
            butts.Direction = MMFeedbacks.Directions.BottomToTop;
            butts.PlayFeedbacks();
        }
    }
}
