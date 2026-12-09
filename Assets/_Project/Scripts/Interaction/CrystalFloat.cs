using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CrystalFloat : MonoBehaviour
{
    [Header("Floating Settings")]
    public float floatAmplitude = 0.15f;
    public float floatSpeed = 2f;

    [Header("Light Settings")]
    public Light2D crystalLight;
    public float minIntensity = 0.8f;
    public float maxIntensity = 1.5f;
    public float pulseSpeed = 2f;

    private Vector3 startPosition;
    private float elapsedTime;

    private void Awake()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        // Di chuyen tinh the len xuong
        float offsetY =
            Mathf.Sin(elapsedTime * floatSpeed)
            * floatAmplitude;

        transform.localPosition =
            startPosition + Vector3.up * offsetY;

        // Hieu ung anh sang manh yeu
        if (crystalLight != null)
        {
            float pulse =
                (Mathf.Sin(elapsedTime * pulseSpeed)
                + 1f) * 0.5f;

            crystalLight.intensity = Mathf.Lerp(
                minIntensity,
                maxIntensity,
                pulse
            );
        }
    }
}