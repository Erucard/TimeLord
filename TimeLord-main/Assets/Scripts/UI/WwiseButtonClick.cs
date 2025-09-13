using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WwiseButtonClick : MonoBehaviour
{
    public void WwiseButtonClickOne()
    {
        AkSoundEngine.PostEvent("ButtonPress1", gameObject);
    }

    public void WwiseButtonClickTwo()
    {
        AkSoundEngine.PostEvent("ButtonPress2", gameObject);
    }
}
