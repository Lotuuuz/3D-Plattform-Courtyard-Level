using UnityEngine;

public class LightPulse : MonoBehaviour
{
    public Light lightSource;
    public float speed = 2f;
    public float intensityMin = 1f;
    public float intensityMax = 2f;

    void Update()
    {
        float t = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        lightSource.intensity = Mathf.Lerp(intensityMin, intensityMax, t);
    }
}