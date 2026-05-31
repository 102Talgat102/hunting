using UnityEngine;
using TMPro;

public class SimpleDayNight : MonoBehaviour
{
    [Header("Sun")]
    public Light sun;

    [Header("Skybox")]
    public Material daySkybox;
    public Material nightSkybox;

    [Header("Audio Objects")]
    public GameObject dayAudioObject;
    public GameObject nightAudioObject;

    [Header("UI")]
    public TMP_Text dayText;
    public int currentDay = 1;

    [Header("Cycle Control")]
    [Range(0f, 1f)]
    public float cycleProgress = 0f;

    public bool autoCycle = false;

    [Header("Durations")]
    public float dayMoveDuration = 120f;
    public float nightDuration = 30f;

    [Header("Rotation")]
    public float morningAngle = 10f;
    public float dayAngle = 25f;
    public float sunYRotation = 170f;

    [Header("Intensity")]
    public float dayIntensity = 10f;
    public float nightIntensity = 0f;

    private bool isNightNow;
    public bool IsNight => isNightNow;

    private void Start()
    {
        if (sun == null) return;

        ApplyCycle(cycleProgress);
        UpdateAmbientSounds();
        UpdateDayUI();
    }

    private void Update()
    {
        if (sun == null) return;

        if (autoCycle)
        {
            float totalDuration = dayMoveDuration + nightDuration;

            if (totalDuration > 0f)
            {
                cycleProgress += Time.deltaTime / totalDuration;

                if (cycleProgress > 1f)
                {
                    cycleProgress = 0f;
                    currentDay++;
                    UpdateDayUI();
                }
            }
        }

        ApplyCycle(cycleProgress);
        UpdateAmbientSounds();
    }

    private void ApplyCycle(float progress)
    {
        float totalDuration = dayMoveDuration + nightDuration;
        if (totalDuration <= 0f) return;

        float currentTime = Mathf.Clamp01(progress) * totalDuration;

        if (currentTime <= dayMoveDuration)
        {
            isNightNow = false;

            float halfDay = dayMoveDuration * 0.5f;

            if (halfDay <= 0f)
            {
                ApplySun(morningAngle, dayIntensity);
                SetDaySkybox();
                return;
            }

            if (currentTime <= halfDay)
            {
                float t = currentTime / halfDay;
                float angleX = Mathf.Lerp(morningAngle, dayAngle, t);

                ApplySun(angleX, dayIntensity);
                SetDaySkybox();
            }
            else
            {
                float t = (currentTime - halfDay) / halfDay;
                float angleX = Mathf.Lerp(dayAngle, morningAngle, t);

                ApplySun(angleX, dayIntensity);
                SetDaySkybox();
            }
        }
        else
        {
            isNightNow = true;

            ApplySun(morningAngle, nightIntensity);
            SetNightSkybox();
        }
    }

    private void ApplySun(float angleX, float intensity)
    {
        sun.transform.rotation = Quaternion.Euler(angleX, sunYRotation, 0f);
        sun.intensity = intensity;
    }

    private void SetDaySkybox()
    {
        if (daySkybox != null && RenderSettings.skybox != daySkybox)
        {
            RenderSettings.skybox = daySkybox;
            DynamicGI.UpdateEnvironment();
        }
    }

    private void SetNightSkybox()
    {
        if (nightSkybox != null && RenderSettings.skybox != nightSkybox)
        {
            RenderSettings.skybox = nightSkybox;
            DynamicGI.UpdateEnvironment();
        }
    }

    private void UpdateAmbientSounds()
    {
        if (isNightNow)
        {
            if (dayAudioObject != null && dayAudioObject.activeSelf)
                dayAudioObject.SetActive(false);

            if (nightAudioObject != null && !nightAudioObject.activeSelf)
                nightAudioObject.SetActive(true);
        }
        else
        {
            if (nightAudioObject != null && nightAudioObject.activeSelf)
                nightAudioObject.SetActive(false);

            if (dayAudioObject != null && !dayAudioObject.activeSelf)
                dayAudioObject.SetActive(true);
        }
    }

    private void UpdateDayUI()
    {
        if (dayText != null)
            dayText.text = currentDay + " day";
    }
}