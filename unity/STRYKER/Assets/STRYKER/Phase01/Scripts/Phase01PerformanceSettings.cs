using UnityEngine;

/// <summary>Mobile defaults. Device-specific 60 FPS validation still requires Android profiling.</summary>
public static class Phase01PerformanceSettings
{
    public static string CurrentQualityName => QualitySettings.names[QualitySettings.GetQualityLevel()];

    public static void Apply()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            QualitySettings.SetQualityLevel(2, true);
        }

        QualitySettings.masterTextureLimit = 2;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
        QualitySettings.vSyncCount = 1;
        QualitySettings.lodBias = 0.8f;
        QualitySettings.shadowDistance = 45f;
        QualitySettings.pixelLightCount = 2;
        QualitySettings.realtimeReflectionProbes = 0;
    }

    public static void SetQuality(int index)
    {
        int clamped = Mathf.Clamp(index, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(clamped, true);
        ApplyMobileTextureBudget();
    }

    private static void ApplyMobileTextureBudget()
    {
        QualitySettings.masterTextureLimit = 2;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
    }
}
