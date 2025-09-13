using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditsScene : MonoBehaviour
{
    public Animation creditsAnim;
    public Animation textAnim;
    void Start()
    {
        PlayStaffImage();
    }

    void PlayStaffImage()
    {
        creditsAnim.Play("creditsnew");
        PlayText();
    }

    void PlayText()
    {
        textAnim.Play("TextAnim");
    }

}
