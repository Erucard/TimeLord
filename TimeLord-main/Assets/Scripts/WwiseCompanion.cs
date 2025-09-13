using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;

public class WwiseCompanion : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        AkSoundEngine.RegisterGameObj(gameObject);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void WwiseCompanionAttack()
    {
        AkSoundEngine.PostEvent("PlayerAttackMelee", gameObject);

        Debug.Log("WwiseCompanionAttack");
    }
}
