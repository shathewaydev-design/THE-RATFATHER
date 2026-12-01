
using UnityEngine;

public class HallucinationWobble : MonoBehaviour
{
    public HallucinationController controller;

    public float wobbleAmount = 8f;
    public float stretchAmount = 0.15f;

    private Quaternion originalRotation;
    private Vector3 originalScale;
    private float phase;

    void Start()
    {
        originalRotation = transform.localRotation;
        originalScale = transform.localScale;
        phase = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        if (controller == null) return;

        if (controller.isHallucinating)
        {
            float intensity = controller.intensity;
            float speed = controller.animationSpeed;

            phase += Time.deltaTime * speed * 4f;

            float wave = Mathf.Sin(phase);
            float wobble = wave * wobbleAmount * intensity;
            float stretch = wave * stretchAmount * intensity;

            transform.localRotation = originalRotation *
                Quaternion.Euler(0f, 0f, wobble);

            transform.localScale = Vector3.Scale(
                originalScale,
                new Vector3(1f - stretch, 1f + stretch, 1f)
            );
        }
        else
        {
            transform.localRotation = originalRotation;
            transform.localScale = originalScale;
        }
    }
}
