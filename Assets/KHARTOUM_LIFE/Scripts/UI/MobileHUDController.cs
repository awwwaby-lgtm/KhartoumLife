using UnityEngine;
using UnityEngine.UI;
using TMPro;
using KhartoumLife.Core;
using KhartoumLife.Player;

namespace KhartoumLife.UI
{
    /// <summary>
    /// Controls the Milestone 1 Mobile HUD: stamina bar, interact prompt,
    /// graphics quality toggle, and player state readout.
    /// </summary>
    public class MobileHUDController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerController player;
        [SerializeField] private Image staminaFill;
        [SerializeField] private GameObject interactPromptRoot;
        [SerializeField] private TMP_Text interactPromptText;
        [SerializeField] private TMP_Text statusBadgeText;
        [SerializeField] private Button qualityCycleButton;
        [SerializeField] private TMP_Text qualityButtonText;

        [Header("Language")]
        [SerializeField] private bool useArabic = true;

        private void Start()
        {
            if (player == null)
            {
                player = FindFirstObjectByType<PlayerController>();
            }

            if (qualityCycleButton != null)
            {
                qualityCycleButton.onClick.AddListener(OnQualityCycleClicked);
            }

            RefreshQualityLabel();
        }

        private void Update()
        {
            if (player == null) return;

            if (staminaFill != null)
            {
                staminaFill.fillAmount = player.MaxStamina > 0f
                    ? player.CurrentStamina / player.MaxStamina
                    : 1f;
            }

            if (interactPromptRoot != null)
            {
                var interactable = player.NearestInteractable;
                bool hasInteractable = interactable != null;
                interactPromptRoot.SetActive(hasInteractable);
                if (hasInteractable && interactPromptText != null)
                {
                    interactPromptText.text = useArabic
                        ? interactable.GetPromptArabic()
                        : interactable.GetPromptEnglish();
                }
            }

            if (statusBadgeText != null)
            {
                statusBadgeText.text = useArabic
                    ? $"الخرطوم لايف | الحالة: {GetArabicState(player.CurrentState)}"
                    : $"KHARTOUM LIFE | {player.CurrentState}";
            }
        }

        private void OnQualityCycleClicked()
        {
            if (QualityPresetManager.Instance != null)
            {
                QualityPresetManager.Instance.CyclePreset();
                RefreshQualityLabel();
            }
        }

        private void RefreshQualityLabel()
        {
            if (qualityButtonText == null || QualityPresetManager.Instance == null) return;

            var preset = QualityPresetManager.Instance.CurrentPreset;
            int fps = QualityPresetManager.Instance.TargetFrameRate;
            qualityButtonText.text = $"{preset.ToString().ToUpper()} ({fps} FPS)";
        }

        private static string GetArabicState(PlayerLocomotionState state)
        {
            return state switch
            {
                PlayerLocomotionState.Idle => "واقف",
                PlayerLocomotionState.Walking => "مشي",
                PlayerLocomotionState.Running => "جري",
                PlayerLocomotionState.Sprinting => "سرعة قصوى",
                PlayerLocomotionState.Crouching => "انحناء",
                PlayerLocomotionState.Jumping => "قفز",
                PlayerLocomotionState.Falling => "سقوط",
                _ => state.ToString()
            };
        }
    }
}
