using UnityEngine;

namespace KhartoumLife.Player
{
    /// <summary>
    /// Working Milestone 1 interactable prop (e.g., Sudanese Wardrobe / Outfit Rack)
    /// that lets the player test the Interact button and outfit switching.
    /// </summary>
    public class SampleInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptArabic = "تبديل الزي السوداني (جلابية)";
        [SerializeField] private string promptEnglish = "Switch Sudanese Outfit (Jalabiya)";

        public string GetPromptArabic() => promptArabic;
        public string GetPromptEnglish() => promptEnglish;

        public void Interact(PlayerController player)
        {
            if (player.TryGetComponent<PlayerAppearance>(out var appearance))
            {
                appearance.ToggleTraditionalSudaneseOutfit();
            }
        }
    }
}
