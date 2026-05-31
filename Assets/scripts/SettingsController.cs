using UnityEngine;
using UnityEngine.UI;
using TMPro;
using StarterAssets;
using System.Globalization;

public class SettingsManager : MonoBehaviour
{
    [Header("Audio")]
    public Slider volumeSlider;
    public Toggle soundToggle;

    [Header("Mouse")]
    public TMP_InputField sensitivityInput;
    public ThirdPersonController controller;

    [Header("Lighting")]
    public Light mainLight;

    [Header("Graphics Objects")]
    public GameObject[] lowOffObjects;
    public GameObject[] mediumOffObjects;
    public GameObject[] highOffObjects;

    [Header("Low Terrain")]
    public float lowDetailDistance = 20f;
    public float lowDetailDensity = 0.2f;
    public float lowTreeDistance = 150f;
    public float lowBillboardStart = 40f;
    public float lowFadeLength = 20f;
    public int lowMaxTrees = 10;

    [Header("Medium Terrain")]
    public float mediumDetailDistance = 40f;
    public float mediumDetailDensity = 0.5f;
    public float mediumTreeDistance = 400f;
    public float mediumBillboardStart = 100f;
    public float mediumFadeLength = 30f;
    public int mediumMaxTrees = 30;

    [Header("High Terrain")]
    public float highDetailDistance = 60f;
    public float highDetailDensity = 1f;
    public float highTreeDistance = 800f;
    public float highBillboardStart = 500f;
    public float highFadeLength = 30f;
    public int highMaxTrees = 60;

    private Terrain[] terrains;

    private void Start()
    {
        terrains = FindObjectsOfType<Terrain>();
        LoadSettings();
    }

    // ================= AUDIO =================

    public void OnVolumeChanged()
    {
        float volume = volumeSlider.value;
        bool sound = soundToggle == null || soundToggle.isOn;

        AudioListener.volume = sound ? volume : 0f;

        PlayerPrefs.SetFloat("volume", volume);
        PlayerPrefs.Save();
    }

    public void OnSoundToggle()
    {
        float volume = volumeSlider != null ? volumeSlider.value : 1f;

        AudioListener.volume = soundToggle.isOn ? volume : 0f;

        PlayerPrefs.SetInt("sound", soundToggle.isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    // ================= SENSITIVITY =================

    public void OnSensitivityChanged()
    {
        string text = sensitivityInput.text.Replace(",", ".");
        float value;

        if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            value = Mathf.Clamp(value, 0f, 15f);

            if (controller != null)
                controller.mouseSensitivity = value;

            sensitivityInput.text = value.ToString(CultureInfo.InvariantCulture);

            PlayerPrefs.SetFloat("sensitivity", value);
            PlayerPrefs.Save();
        }
    }

    // ================= GRAPHICS =================

    public void SetLowGraphics()
    {
        ApplyGraphicsObjects(lowOffObjects);
        ApplyTerrain(lowDetailDistance, lowDetailDensity, lowTreeDistance, lowBillboardStart, lowFadeLength, lowMaxTrees);

        // ❌ без теней
        if (mainLight != null)
            mainLight.shadows = LightShadows.None;

        PlayerPrefs.SetInt("graphics", 0);
        PlayerPrefs.Save();
    }

    public void SetMediumGraphics()
    {
        ApplyGraphicsObjects(mediumOffObjects);
        ApplyTerrain(mediumDetailDistance, mediumDetailDensity, mediumTreeDistance, mediumBillboardStart, mediumFadeLength, mediumMaxTrees);

        // 🟨 жесткие тени
        if (mainLight != null)
            mainLight.shadows = LightShadows.Hard;

        PlayerPrefs.SetInt("graphics", 1);
        PlayerPrefs.Save();
    }

    public void SetHighGraphics()
    {
        ApplyGraphicsObjects(highOffObjects);
        ApplyTerrain(highDetailDistance, highDetailDensity, highTreeDistance, highBillboardStart, highFadeLength, highMaxTrees);

        // 🟩 мягкие тени
        if (mainLight != null)
            mainLight.shadows = LightShadows.Soft;

        PlayerPrefs.SetInt("graphics", 2);
        PlayerPrefs.Save();
    }

    private void ApplyGraphicsObjects(GameObject[] offList)
    {
        SetObjects(lowOffObjects, true);
        SetObjects(mediumOffObjects, true);
        SetObjects(highOffObjects, true);

        SetObjects(offList, false);
    }

    private void SetObjects(GameObject[] objs, bool state)
    {
        if (objs == null) return;

        foreach (GameObject obj in objs)
        {
            if (obj != null)
                obj.SetActive(state);
        }
    }

    private void ApplyTerrain(float detailDist, float density, float treeDist, float billboard, float fade, int maxTrees)
    {
        foreach (Terrain t in terrains)
        {
            if (t == null) continue;

            t.detailObjectDistance = detailDist;
            t.detailObjectDensity = density;
            t.treeDistance = treeDist;
            t.treeBillboardDistance = billboard;
            t.treeCrossFadeLength = fade;
            t.treeMaximumFullLODCount = maxTrees;
        }
    }

    // ================= LOAD =================

    private void LoadSettings()
    {
        float volume = PlayerPrefs.GetFloat("volume", 1f);
        bool sound = PlayerPrefs.GetInt("sound", 1) == 1;
        float sensitivity = PlayerPrefs.GetFloat("sensitivity", 1f);
        int graphics = PlayerPrefs.GetInt("graphics", 2);

        if (volumeSlider != null)
            volumeSlider.value = volume; 

        if (soundToggle != null)
            soundToggle.isOn = sound;

        AudioListener.volume = sound ? volume : 0f;

        if (sensitivityInput != null)
            sensitivityInput.text = sensitivity.ToString(CultureInfo.InvariantCulture);

        if (controller != null)
            controller.mouseSensitivity = sensitivity;

        if (graphics == 0) SetLowGraphics();
        else if (graphics == 1) SetMediumGraphics();
        else SetHighGraphics();
    }
}