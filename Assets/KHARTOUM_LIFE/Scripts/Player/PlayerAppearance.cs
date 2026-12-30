using UnityEngine;

namespace KhartoumLife.Player
{
    public enum ClothingStyle
    {
        CasualModern = 0,
        SudaneseJalabiya = 1
    }

    /// <summary>
    /// Modular character customization system for KHARTOUM LIFE.
    /// Supports shirts, trousers, shoes, hairstyles, and traditional Sudanese clothing (Jalabiya / Imma).
    /// </summary>
    public class PlayerAppearance : MonoBehaviour
    {
        [Header("Body Renderers")]
        [SerializeField] private Renderer shirtRenderer;
        [SerializeField] private Renderer trousersRenderer;
        [SerializeField] private Renderer shoesRenderer;
        [SerializeField] private GameObject[] hairstyleOptions;
        [SerializeField] private GameObject jalabiyaRoot;
        [SerializeField] private GameObject modernOutfitRoot;

        [Header("Color Palettes")]
        [SerializeField] private Color[] shirtColors = { Color.white, new Color(0.15f, 0.35f, 0.65f), new Color(0.75f, 0.25f, 0.2f), new Color(0.2f, 0.5f, 0.3f) };
        [SerializeField] private Color[] trouserColors = { new Color(0.12f, 0.14f, 0.2f), new Color(0.35f, 0.28f, 0.2f), Color.black };
        [SerializeField] private Color[] shoeColors = { new Color(0.15f, 0.12f, 0.1f), Color.white, new Color(0.45f, 0.28f, 0.15f) };

        public int ShirtIndex { get; private set; }
        public int TrousersIndex { get; private set; }
        public int ShoesIndex { get; private set; }
        public int HairstyleIndex { get; private set; }
        public ClothingStyle CurrentStyle { get; private set; } = ClothingStyle.CasualModern;

        public void ApplyAppearance(ClothingStyle style, int shirtIdx, int trousersIdx, int shoesIdx, int hairIdx)
        {
            CurrentStyle = style;
            ShirtIndex = shirtColors.Length > 0 ? Mathf.Abs(shirtIdx) % shirtColors.Length : 0;
            TrousersIndex = trouserColors.Length > 0 ? Mathf.Abs(trousersIdx) % trouserColors.Length : 0;
            ShoesIndex = shoeColors.Length > 0 ? Mathf.Abs(shoesIdx) % shoeColors.Length : 0;
            HairstyleIndex = hairstyleOptions != null && hairstyleOptions.Length > 0
                ? Mathf.Abs(hairIdx) % hairstyleOptions.Length
                : 0;

            bool isJalabiya = style == ClothingStyle.SudaneseJalabiya;
            if (jalabiyaRoot != null) jalabiyaRoot.SetActive(isJalabiya);
            if (modernOutfitRoot != null) modernOutfitRoot.SetActive(!isJalabiya);

            if (shirtRenderer != null && shirtColors.Length > 0)
            {
                shirtRenderer.material.color = shirtColors[ShirtIndex];
            }

            if (trousersRenderer != null && trouserColors.Length > 0)
            {
                trousersRenderer.material.color = trouserColors[TrousersIndex];
            }

            if (shoesRenderer != null && shoeColors.Length > 0)
            {
                shoesRenderer.material.color = shoeColors[ShoesIndex];
            }

            if (hairstyleOptions != null)
            {
                for (int i = 0; i < hairstyleOptions.Length; i++)
                {
                    if (hairstyleOptions[i] != null)
                    {
                        hairstyleOptions[i].SetActive(i == HairstyleIndex);
                    }
                }
            }
        }

        public void ToggleTraditionalSudaneseOutfit()
        {
            ClothingStyle next = CurrentStyle == ClothingStyle.CasualModern
                ? ClothingStyle.SudaneseJalabiya
                : ClothingStyle.CasualModern;
            ApplyAppearance(next, ShirtIndex, TrousersIndex, ShoesIndex, HairstyleIndex);
        }
    }
}
