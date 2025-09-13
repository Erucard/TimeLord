using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;

public class OnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    //Detect if the Cursor starts to pass over the GameObject

    public MMF_Player feedbackplayer;
    
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        feedbackplayer.Direction = MMFeedbacks.Directions.TopToBottom;
        feedbackplayer.PlayFeedbacks();
        Debug.Log("Cursor Entering " + name + " GameObject");

        AkSoundEngine.PostEvent("ButtonHover", gameObject); // WWISE
    }

    //Detect when Cursor leaves the GameObject
    public void OnPointerExit(PointerEventData pointerEventData)
    {
        //Output the following message with the GameObject's name
        feedbackplayer.Direction = MMFeedbacks.Directions.BottomToTop;
        feedbackplayer.PlayFeedbacks();
        Debug.Log("Cursor Exiting " + name + " GameObject");
    }
}