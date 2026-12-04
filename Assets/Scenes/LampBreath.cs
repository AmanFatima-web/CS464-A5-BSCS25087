using UnityEngine;

// Lamp jo saans leta hai: Perlin noise smooth hai, Random.value jitter karta hai.
[RequireComponent(typeof(Light))]
public class LampBreath : MonoBehaviour
{
    [SerializeField] float baseIntensity = 1.5f;
    [SerializeField] float amount = 0.25f;
    [SerializeField] float speed = 1.2f;

    Light lamp;
    float seed;

    void Awake()
    {
        lamp = GetComponent<Light>();
        seed = Random.value * 100f;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        lamp.intensity = baseIntensity + noise * amount;
    }
}
