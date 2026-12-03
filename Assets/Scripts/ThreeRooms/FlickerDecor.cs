using UnityEngine;

namespace ParallaxGame
{
    // FlickerDecor
    // -------------------------------------------------------------------------
    // Makes a light flicker like a candle or fire. Purely decorative.
    [RequireComponent(typeof(Light))]
    public class FlickerDecor : MonoBehaviour
    {
        [SerializeField] private float amount = 0.25f;
        [SerializeField] private float speed = 7f;

        private Light lamp;
        private float baseIntensity;
        private float seed;

        private void Awake()
        {
            lamp = GetComponent<Light>();
            baseIntensity = lamp.intensity;
            seed = Random.value * 100f;
        }

        private void Update()
        {
            float n = Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f;
            lamp.intensity = baseIntensity * (1f + n * 2f * amount);
        }
    }
}
