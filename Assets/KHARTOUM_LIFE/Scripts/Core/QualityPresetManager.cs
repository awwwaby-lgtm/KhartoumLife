using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace KhartoumLife.Core
{
    public enum GraphicsPreset
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    /// <summary>
    /// Controls Android graphics presets (LOW / MEDIUM / HIGH) and target frame rate (30 / 60 FPS).
    /// </summary>
    public class QualityPresetManager : MonoBehaviour
    {
        public static QualityPresetManager Instance { get; private set; }

        [Header("Default Mobile Settings")]
        [SerializeField] private GraphicsPreset defaultPreset = GraphicsPreset.Medium;
        [SerializeField] private bool allow60FpsOnHigh = false;

        public GraphicsPreset CurrentPreset { get; private set; }
        public int TargetFrameRate { get; private set; } = 30;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Disable VSync on mobile so Application.targetFrameRate controls frame pacing
            QualitySettings.vSyncCount = 0;
            ApplyPreset(defaultPreset, allow60FpsOnHigh);
        }

        public void ApplyPreset(GraphicsPreset preset, bool enable60Fps = false)
        {
            CurrentPreset = preset;

            // Map preset index if QualitySettings has matching Low/Medium/High levels
            if (QualitySettings.names.Length > (int)preset)
            {
                QualitySettings.SetQualityLevel((int)preset, true);
            }

            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

            switch (preset)
            {
                case GraphicsPreset.Low:
                    TargetFrameRate = 30;
                    if (urpAsset != null)
                    {
                        urpAsset.renderScale = 0.75f;
                        urpAsset.msaaSampleCount = 1;
                        urpAsset.shadowDistance = 25f;
                    }
                    break;

                case GraphicsPreset.Medium:
                    TargetFrameRate = 30;
                    if (urpAsset != null)
                    {
                        urpAsset.renderScale = 0.90f;
                        urpAsset.msaaSampleCount = 2;
                        urpAsset.shadowDistance = 50f;
                    }
                    break;

                case GraphicsPreset.High:
                    TargetFrameRate = enable60Fps ? 60 : 30;
                    if (urpAsset != null)
                    {
                        urpAsset.renderScale = 1.0f;
                        urpAsset.msaaSampleCount = 4;
                        urpAsset.shadowDistance = 85f;
                    }
                    break;
            }

            Application.targetFrameRate = TargetFrameRate;
        }

        public void CyclePreset()
        {
            int next = ((int)CurrentPreset + 1) % 3;
            GraphicsPreset nextPreset = (GraphicsPreset)next;
            ApplyPreset(nextPreset, nextPreset == GraphicsPreset.High && allow60FpsOnHigh);
        }

        public void Set60FpsMode(bool enabled)
        {
            allow60FpsOnHigh = enabled;
            if (CurrentPreset == GraphicsPreset.High)
            {
                TargetFrameRate = enabled ? 60 : 30;
                Application.targetFrameRate = TargetFrameRate;
            }
        }
    }
}
