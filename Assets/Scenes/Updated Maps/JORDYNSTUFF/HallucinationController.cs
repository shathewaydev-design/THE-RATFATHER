
using UnityEngine;
using UnityEngine.Rendering;

public class HallucinationController : MonoBehaviour
{

    public Volume hallucinationVolume;

    public bool isHallucinating = false;

    [Range(0f, 1f)]
    public float intensity = 0.5f;

    [Range(0f, 1f)]
    public float animationSpeed = 0.5f;

    public void NormalMode()
    {
        isHallucinating = false;
    }

    public void HallucinationMode()
    {
        isHallucinating = true;
    }

    public void SetIntensity(float value)
    {
        intensity = value;
    }

    public void SetSpeed(float value)
    {
        animationSpeed = value;
    }

    void Update()
{
    if (hallucinationVolume != null)
    {
        hallucinationVolume.weight =
            isHallucinating ? intensity : 0f;
    }
}
}