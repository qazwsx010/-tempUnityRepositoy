using UnityEngine;
using TMPro;

public class InteractHintUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private TextMeshProUGUI blockedHintText;
    [SerializeField] private PlayerInteractionSystem interactionSystem;

    private void Start()
    {
        if (interactionSystem == null)
            interactionSystem = FindFirstObjectByType<PlayerInteractionSystem>();

        if (interactionSystem == null)
            Debug.LogWarning("[InteractHintUI] PlayerInteractionSystem을 찾을 수 없습니다.");
    }

    private void Update()
    {
        if (interactionSystem == null) return;

        hintText.enabled = interactionSystem.CanInteractWithCurrent;

        if (blockedHintText != null)
        {
            bool isBlocked = !interactionSystem.CanInteractWithCurrent
                          && interactionSystem.CurrentInteractable != null;

            string hint = isBlocked ? interactionSystem.BlockedHint : "";
            blockedHintText.enabled = !string.IsNullOrEmpty(hint);
            if (blockedHintText.enabled)
                blockedHintText.text = hint;
        }
    }
}
