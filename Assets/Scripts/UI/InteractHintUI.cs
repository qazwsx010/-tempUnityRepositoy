using UnityEngine;
using TMPro;

public class InteractHintUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hintText;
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
        hintText.enabled = interactionSystem != null && interactionSystem.CanInteractWithCurrent;
    }
}
