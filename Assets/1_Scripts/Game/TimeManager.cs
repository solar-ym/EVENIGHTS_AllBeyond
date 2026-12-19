using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TimeManager : MonoBehaviour
{
    [Header("Time Related Stuff")]
    [SerializeField] private Light2D globalLight;
    [SerializeField] private Light2D playerLight;
    [SerializeField] private List<Light2D> characterLights = new List<Light2D>();

    [Header("Light Configs")]
    [Tooltip("Day / Sunset / Night / Sunrise")]
    [SerializeField] private List<Color> timeColors = new List<Color>();
    [SerializeField] private float playerLightMaxIntensity = 0.34f;

    [Header("Time Monitor")]
    [SerializeField][Range(0.0f, 30.0f)] private float time = 1.0f;

    public float clock = 0.0f;
    private float lerpScale = 0.0f;

    public int charWithLight = 0;
    private bool lightOn = true;

    void Update()
    {
        clock += Time.deltaTime;
        time += (1f / 10f) * Time.deltaTime;

        if (time >= 30)
        {
            time = 0.0f;
            clock = 0.0f;
        }

        PersistentValues.day_time = time;

        lerpScale = PersistentValues.day_time / 30;

        // All time updates
        UpdateGlobalLight();
    }

    private void UpdateGlobalLight()
    {
        if (lerpScale < 0.17f) // morning
        {
            float t = Mathf.InverseLerp(0.0f, 0.17f, lerpScale);
            globalLight.color = Color.Lerp(timeColors[2], timeColors[3], t);
            Debug.Log(Color.Lerp(timeColors[2], timeColors[3], t));
        }
        else if (lerpScale < 0.5f) // day
        {
            float t = Mathf.InverseLerp(0.17f, 0.5f, lerpScale);
            if (lightOn)
            {
                CloseCharLight();
                ClosePlayerLight();
            }
            globalLight.color = Color.Lerp(timeColors[3], timeColors[0], t);
        }
        else if (lerpScale < 0.67f) // sunset
        {
            float t = Mathf.InverseLerp(0.5f, 0.67f, lerpScale);
            globalLight.color = Color.Lerp(timeColors[0], timeColors[1], t);
        }
        else
        {
            float t = Mathf.InverseLerp(0.67f, 1.0f, lerpScale);
            if (!lightOn)
            {
                OpenCharLight();
                OpenPlayerLight();
            }
            globalLight.color = Color.Lerp(timeColors[1], timeColors[2], t);
        }
    }
        
    private void OpenCharLight()
    {
        charWithLight = Random.Range(0, 3);

        StartCoroutine(InternalCharLight(0.0f, 1.0f));

        lightOn = true;
    }
        
    private void CloseCharLight()
    {
        characterLights[charWithLight].intensity = 0.0f;

        StartCoroutine(InternalCharLight(1.0f, 0.0f));

        lightOn = false;
    }

    public void OpenPlayerLight()
    {
        StartCoroutine(InternalPlayerLight(0.0f, 0.34f));
    }

    public void ClosePlayerLight()
    {
        StartCoroutine(InternalPlayerLight(0.34f, 0.0f));
    }

    private IEnumerator InternalCharLight(float min, float max)
    {
        float t = 0.0f;
        float currentTime = 0.0f;

        while (t < 1.0f)
        {
            currentTime += Time.deltaTime;
            t = Mathf.Clamp01(currentTime / 1.0f);

            characterLights[charWithLight].intensity = Mathf.Lerp(min, max, t);

            yield return null;
        }

        yield return null;
    }

    private IEnumerator InternalPlayerLight(float min, float max)
    {
        float t = 0.0f;
        float currentTime = 0.0f;

        while (t < 1.0f)
        {
            currentTime += Time.deltaTime;
            t = Mathf.Clamp01(currentTime / 1.0f);
            playerLight.intensity = Mathf.Lerp(min, max, t);

            yield return null;
        }

        yield return null;
    }
}
