
using UnityEngine;

public class HallucinationFloat : MonoBehaviour
{
    public HallucinationController controller;

    public float floatHeight = 2f;
    public float rotationSpeed = 45f;

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private float phase;

    void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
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

            float height = (Mathf.Sin(phase) + 1f)
                * 0.5f * floatHeight * intensity;

            transform.localPosition = originalPosition
                + Vector3.up * height;

            transform.Rotate(Vector3.up,
                rotationSpeed * speed * intensity
                * Time.deltaTime);
        }
        else
        {
            transform.localPosition = originalPosition;
            transform.localRotation = originalRotation;
        }
    }
}
