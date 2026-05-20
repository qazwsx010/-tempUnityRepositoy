using UnityEngine;
using UnityEngine.UI;

public class HoldGaugeUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractionSystem interactionSystem;
    [SerializeField] private GameObject gaugeRoot;
    [SerializeField] private Image fillImage;

    private void Start()
    {
        if (interactionSystem == null)
            interactionSystem = FindFirstObjectByType<PlayerInteractionSystem>();
    }

    private void Update()
    {
        bool show = interactionSystem != null
                 && interactionSystem.CanInteractWithCurrent
                 && interactionSystem.CurrentInteractable.RequiresHold;

        gaugeRoot.SetActive(show);

        if (show)
            fillImage.fillAmount = interactionSystem.HoldProgress;
    }
}
