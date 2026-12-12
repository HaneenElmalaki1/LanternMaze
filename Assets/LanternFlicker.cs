using UnityEngine;

public class LanternFlicker : MonoBehaviour
{
    public float baseIntensity = 3f;
    public float flickerAmount = 0.6f;
    public float flickerSpeed = 3f;

    Light lanternLight;

    void Start()
    {
        lanternLight = GetComponent<Light>();
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        lanternLight.intensity = baseIntensity + (noise - 0.5f) * 2f * flickerAmount;
    }
}