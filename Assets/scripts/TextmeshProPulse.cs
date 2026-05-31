using UnityEngine;
using TMPro;

public class PulseTextTMP : MonoBehaviour
{
    [Header("Pulse Settings")]
    public float pulseSpeed = 2f;     // скорость пульсации
    public float pulseAmount = 0.1f;  // насколько увеличивается

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    } 

    void Update()
    {
        float scale = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = originalScale * scale;
    }
}