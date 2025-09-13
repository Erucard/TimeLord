using UnityEngine;
using MoreMountains.Tools;

public class TestBar : MonoBehaviour
{
    // we'll want to drag and drop a progress bar into that slot to get a reference to our bar
    public MMProgressBar TargetProgressBar;
    // a value between 0 and 100, maybe in our game that'd be our main character's health value
    [Range(0f, 100f)] public float value;
    // a test button to display in our inspector and let us call the ChangeBarValue method
    [MMInspectorButton("ChangeBarValue")] public bool ChangeBarValueBtn;

    void ChangeBarValue()
    {
        TargetProgressBar.UpdateBar(value, 0f, 100f, true);
    }
}