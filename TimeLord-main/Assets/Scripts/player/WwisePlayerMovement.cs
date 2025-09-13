using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WwiseMovement : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        AkSoundEngine.RegisterGameObj(gameObject);
    }



    public void PlayerFootstep()
    {
        AkSoundEngine.PostEvent("PlayerLocomotion", gameObject);
        Debug.Log("Footstep Posted");
    }
}