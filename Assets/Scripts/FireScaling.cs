using UnityEngine;

public class FireScaling : MonoBehaviour
{
    [Header("Что масштабировать")] [Tooltip("Если true — масштабируется размер частиц")]
    public bool scaleSize = true;

    [Tooltip("Если true — масштабируется скорость частиц")]
    public bool scaleSpeed = true;

    [Tooltip("Как считать фактор масштаба: MaxComponent / Average / X")]
    public ScaleMode scaleMode = ScaleMode.MaxComponent;

    // кеш
    ParticleSystem ps;
    ParticleSystem.MainModule main;
    float baseStartSizeMul;
    float baseStartSpeedMul;

    public enum ScaleMode
    {
        MaxComponent,
        Average,
        X
    }

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        main = ps.main;

        // сохраним исходные множители
        baseStartSizeMul = main.startSizeMultiplier;
        baseStartSpeedMul = main.startSpeedMultiplier;
    }

    void Update()
    {
        // получаем масштабы (мировой масштаб, чтобы учесть все родителей)
        Vector3 lossy = transform.lossyScale;

        float factor = 1f;
        switch (scaleMode)
        {
            case ScaleMode.MaxComponent:
                factor = Mathf.Max(lossy.x, Mathf.Max(lossy.y, lossy.z));
                break;
            case ScaleMode.Average:
                factor = (lossy.x + lossy.y + lossy.z) / 3f;
                break;
            case ScaleMode.X:
                factor = lossy.x;
                break;
        }

        // Применяем к параметрам
        if (scaleSize)
            main.startSizeMultiplier = baseStartSizeMul * factor;
        if (scaleSpeed)
            main.startSpeedMultiplier = baseStartSpeedMul * factor;
    }
}
