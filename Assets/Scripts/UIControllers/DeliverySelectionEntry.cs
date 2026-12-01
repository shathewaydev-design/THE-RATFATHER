using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliverySelectionEntry : MonoBehaviour
{
    [SerializeField] private Image cheeseIcon;
    [SerializeField] private TMP_Text cheeseName;
    [SerializeField] private TMP_Text qualityText;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text availableText;

    [SerializeField] private Button increaseButton;
    [SerializeField] private Button decreaseButton;

    public void Setup(DeliveryUIController controller, DeliveryItem item)
    {
        FinalResultCheese_Runtime cheese = item.cheese;

        cheeseIcon.sprite = cheese.finalResultCheese.icon;
        cheeseName.text = cheese.finalResultCheese.cheeseName;
        qualityText.text = cheese.quality.ToString();

        quantityText.text = item.quantity.ToString();

        availableText.text = "Available: " + item.inventorySlot.quantity;

        increaseButton.onClick.RemoveAllListeners();
        decreaseButton.onClick.RemoveAllListeners();

        increaseButton.onClick.AddListener(() => controller.IncreaseQuantity(item));

        decreaseButton.onClick.AddListener(() => controller.DecreaseQuantity(item));
    }
}