using UnityEngine;

public class TorchFlicker : MonoBehaviour
{
    public Light torchLight;

    [Header("Flicker Settings")]
    public float minIntensity = 16f;
    public float maxIntensity = 20f;
    public float flickerSpeed = 5f;

    private float randomOffset;
    
    void Start()
    {
        if (torchLight == null)
            torchLight = GetComponent<Light>();

        randomOffset = Random.Range(0f, 100f);
        
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, randomOffset);

        torchLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise );
        
    }
}
