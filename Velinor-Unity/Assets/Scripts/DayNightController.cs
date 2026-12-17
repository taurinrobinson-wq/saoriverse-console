using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

[System.Serializable]
public struct DrivenLightData
{
    public Light light;
    public float dayIntensity;
    public float nightIntensity;
}

[ExecuteAlways]
public class DayNightController : MonoBehaviour
{
    [Header("Volumes (Atmospheric Mood)")]
    public Volume dayVolume;
    public Volume nightVolume;

    [Header("Global Natural Light (Sun/Moon)")]
    public Light[] directionalLights; 
    public Color dayLightColor = new Color(1f, 0.95f, 0.8f);
    public Color nightLightColor = new Color(0.2f, 0.3f, 0.6f);
    public float dayGlobalIntensity = 1.3f;
    public float nightGlobalIntensity = 0.02f;

    [Header("Window / Scene-Specific Natural Lights")]
    public DrivenLightData[] drivenNaturalLights;

    [Header("Ambient Lighting (Darkness Control)")]
    public Color dayAmbientColor = new Color(0.5f, 0.5f, 0.5f);
    public Color nightAmbientColor = new Color(0.01f, 0.01f, 0.03f); 
    public float dayAmbientIntensity = 1.0f;
    public float nightAmbientIntensity = 0.05f; 

    [Header("Skybox")]
    public Material skyboxMaterial;
    public Color daySkyColor = new Color(0.5f, 0.7f, 1f);
    public Color nightSkyColor = new Color(0.02f, 0.02f, 0.1f);
    public Color dayCloudColor = Color.white;
    public Color nightCloudColor = new Color(0.1f, 0.1f, 0.3f);

    [Header("Time Control")]
    [Range(0, 1)]
    public float timeOfDay = 0f; // 0 = Day, 1 = Night

    void Update()
    {
        // 1. Blend Post-Processing Volumes
        if (dayVolume != null) dayVolume.weight = 1f - timeOfDay;
        if (nightVolume != null) nightVolume.weight = timeOfDay;

        // 2. Update Global Natural Lights
        if (directionalLights != null)
        {
            foreach (var l in directionalLights)
            {
                if (l == null) continue;
                l.color = Color.Lerp(dayLightColor, nightLightColor, timeOfDay);
                l.intensity = Mathf.Lerp(dayGlobalIntensity, nightGlobalIntensity, timeOfDay);
            }
        }

        // 3. Update Window / Driven Natural Lights
        if (drivenNaturalLights != null)
        {
            foreach (var data in drivenNaturalLights)
            {
                if (data.light == null) continue;
                data.light.intensity = Mathf.Lerp(data.dayIntensity, data.nightIntensity, timeOfDay);
                // Also tint them with the global natural light color
                data.light.color = Color.Lerp(dayLightColor, nightLightColor, timeOfDay);
            }
        }

        // 4. Update Ambient Light
        RenderSettings.ambientMode = AmbientMode.Flat; 
        RenderSettings.ambientLight = Color.Lerp(dayAmbientColor, nightAmbientColor, timeOfDay);
        RenderSettings.ambientIntensity = Mathf.Lerp(dayAmbientIntensity, nightAmbientIntensity, timeOfDay);

        // 5. Update Skybox
        if (skyboxMaterial != null)
        {
            if (skyboxMaterial.HasProperty("_SkyColor"))
                skyboxMaterial.SetColor("_SkyColor", Color.Lerp(daySkyColor, nightSkyColor, timeOfDay));
            if (skyboxMaterial.HasProperty("_CloudColor"))
                skyboxMaterial.SetColor("_CloudColor", Color.Lerp(dayCloudColor, nightCloudColor, timeOfDay));
            if (skyboxMaterial.HasProperty("_HorizonColor"))
                skyboxMaterial.SetColor("_HorizonColor", Color.Lerp(daySkyColor, nightSkyColor, timeOfDay));
        }
    }

    [ContextMenu("Auto Find Assets")]
    public void AutoFindAssets()
    {
        var allLights = FindObjectsByType<Light>(FindObjectsSortMode.None);
        List<Light> dirList = new List<Light>();
        List<DrivenLightData> drivenList = new List<DrivenLightData>();

        foreach (var l in allLights)
        {
            if (l.type == LightType.Directional)
            {
                dirList.Add(l);
            }
            else if (l.name.ToLower().Contains("window"))
            {
                drivenList.Add(new DrivenLightData {
                    light = l,
                    dayIntensity = l.intensity,
                    nightIntensity = 0.01f // Default to off at night
                });
            }
        }
        directionalLights = dirList.ToArray();
        drivenNaturalLights = drivenList.ToArray();
        
        skyboxMaterial = RenderSettings.skybox;
    }
}









