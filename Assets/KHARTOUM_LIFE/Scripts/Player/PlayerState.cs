namespace KhartoumLife.Player
{
    public enum PlayerLocomotionState
    {
        Idle,
        Walking,
        Running,
        Sprinting,
        Crouching,
        Jumping,
        Falling
    }

    public interface IInteractable
    {
        string GetPromptArabic();
        string GetPromptEnglish();
        void Interact(PlayerController player);
    }
}
