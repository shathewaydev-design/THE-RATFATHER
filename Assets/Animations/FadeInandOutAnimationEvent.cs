using UnityEngine;

public class FadeInandOutAnimationEvent : MonoBehaviour
{
    public void OnFadeAnimationFinished()
    {
        ComicCutsceneManager.Instance.OnFadeAnimationFinished();
    }
}
