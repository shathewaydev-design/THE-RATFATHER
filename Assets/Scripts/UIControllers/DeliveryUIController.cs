using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using StarterAssets;

public class DeliveryUIController : MonoBehaviour
{
    public static DeliveryUIController Instance;

    [Header("UI")]
    [SerializeField] private GameObject deliveryPanel;
    [SerializeField] private TMP_Text selectedQuantityText;
    [SerializeField] private TMP_Text requestedQuantityText;

    [Header("Selected Cheese UI")]
    [SerializeField] private Transform selectedItemsParent;
    [SerializeField] private GameObject selectedItemPrefab;
    private RequestData currentRequest;

    // All cheeses selected for this delivery.
    private List<DeliveryItem> selectedItems = new();

    // Keep the buttons so we can update their selection highlights.
    private List<CheeseButton> selectedButtons = new();

    public IReadOnlyList<DeliveryItem> SelectedItems => selectedItems;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }


    public void OpenDelivery(RequestData request)
    {
        if (request == null)
        {
            Debug.LogWarning("Cannot open delivery UI: request is null.");
            return;
        }

        currentRequest = request;
        ClearSelection();

        deliveryPanel.SetActive(true);

        requestedQuantityText.text = "Requested: " + request.requestQuantity;

        // Open the inventory directly in cheese selection mode.
        InventoryUIController.Instance.OpenInventoryForDelivery();
    }


    // Called by CheeseButton when the player clicks a cheese.
    public void ToggleCheeseSelection(CheeseButton button)
    {
        if (button == null || button.cheeseInventorySlot == null)
            return;

        CheeseInventorySlot slot = button.cheeseInventorySlot;

        DeliveryItem existingItem = selectedItems.Find(item => item.inventorySlot == slot);

        if (existingItem != null)
        {
            selectedItems.Remove(existingItem);
            button.SetSelected(false);
        }
        else
        {
            if (slot.quantity <= 0)
                return;

            selectedItems.Add(new DeliveryItem
            {
                inventorySlot = slot,
                cheese = slot.finalResultCheeseRuntime,
                quantity = 1
            });

            button.SetSelected(true);
        }

        RefreshSelectionUI();
    }


    // Connect these methods to  + and - UI buttons.
    public void IncreaseQuantity(DeliveryItem item)
    {
        if (item == null || item.inventorySlot == null)
            return;

        if (item.quantity >= item.inventorySlot.quantity)
            return;

        item.quantity++;

        RefreshSelectionUI();
    }

    public void DecreaseQuantity(DeliveryItem item)
    {
        if (item == null)
            return;

        if (item.quantity > 1)
        {
            item.quantity--;
        }
        else
        {
            // Remove the entire selection when it reaches zero.
            selectedItems.Remove(item);
            ResetButtonHighlight(item.inventorySlot);
        }

        RefreshSelectionUI();
    }
    private void ResetButtonHighlight(CheeseInventorySlot slot)
    {
        // The inventory UI button can be found by its slot reference.
        // This is only needed if you want to clear the selection highlight.
        foreach (CheeseButton button in FindObjectsByType<CheeseButton>(FindObjectsSortMode.None))
        {
            if (button.cheeseInventorySlot == slot)
            {
                button.SetSelected(false);
                break;
            }
        }
    }

    private void RefreshSelectionUI()
    {
        foreach (Transform child in selectedItemsParent)
        {
            Destroy(child.gameObject);
        }

        foreach (DeliveryItem item in selectedItems)
        {
            GameObject entryObject = Instantiate(selectedItemPrefab,selectedItemsParent);

            DeliverySelectionEntry entry = entryObject.GetComponent<DeliverySelectionEntry>();

            entry.Setup(this, item);
        }

        int total = GetTotalSelectedQuantity();

        selectedQuantityText.text = "Selected: " + total;
    }

    private void AdjustQuantity(CheeseButton button, int amount)
    {
        if (button == null)
            return;

        DeliveryItem item = selectedItems.Find(selected => selected.cheese == button.cheeseInventorySlot.finalResultCheeseRuntime);

        if (item == null)
            return;

        int newQuantity = item.quantity + amount;

        // Don't allow zero or negative quantities.
        if (newQuantity <= 0)
            return;

        // Don't allow selecting more than the inventory contains.
        if (newQuantity > button.cheeseInventorySlot.quantity)
            return;

        item.quantity = newQuantity;

        RefreshSelectionUI();
    }


    public int GetSelectedQuantity(CheeseButton button)
    {
        if (button == null || button.cheeseInventorySlot == null)
            return 0;

        DeliveryItem item = selectedItems.Find(selected => selected.cheese == button.cheeseInventorySlot.finalResultCheeseRuntime);

        return item != null ? item.quantity : 0;
    }


    private int GetTotalSelectedQuantity()
    {
        int total = 0;

        foreach (DeliveryItem item in selectedItems)
        {
            total += item.quantity;
        }

        return total;
    }


    private List<DeliveryItem> GetItemsToConsume()
    {
        List<DeliveryItem> itemsToConsume = new();

        int remaining = currentRequest.requestQuantity;

        foreach (DeliveryItem item in selectedItems)
        {
            if (remaining <= 0)
                break;

            int amountToConsume = Mathf.Min(item.quantity,remaining);

            itemsToConsume.Add(new DeliveryItem
            {
                inventorySlot = item.inventorySlot,
                cheese = item.cheese,
                quantity = amountToConsume
            });

            remaining -= amountToConsume;
        }

        return itemsToConsume;
    }

    public void SubmitDelivery()
    {
        if (currentRequest == null || selectedItems.Count == 0)
            return;

        // Validate all selected inventory slots.
        foreach (DeliveryItem item in selectedItems)
        {
            if (item.inventorySlot == null || item.cheese == null ||item.quantity <= 0)
            {
                Debug.LogWarning("Invalid delivery selection.");
                return;
            }

            if (!InventorySystem.Instance.cheeseInventory.Contains(item.inventorySlot))
            {
                Debug.LogWarning("Selected cheese no longer exists.");
                return;
            }

            if (item.inventorySlot.quantity < item.quantity)
            {
                Debug.LogWarning("Not enough cheese in inventory.");
                return;
            }
        }

        // This list contains only the quantities that will be consumed.
        List<DeliveryItem> itemsToConsume = GetItemsToConsume();

        // Consume the cheese from the exact selected slots.
        foreach (DeliveryItem item in itemsToConsume)
        {
            bool removed = InventorySystem.Instance.RemoveCheeseFromSlot(item.inventorySlot,item.quantity);

            if (!removed)
            {
                Debug.LogError("Failed to remove cheese from inventory.");
                return;
            }
        }

        // Evaluate the original full submission, not the capped consumption.
        RequestResult result = RequestManager.Instance.CompleteRequest(currentRequest,selectedItems);

        if (result == null)
        {
            Debug.LogError("Request completion failed.");
            return;
        }

        UIManager_New.Instance.UpdateCurrency();

        Debug.Log($"Delivery completed. Points: {result.correctRequirements}, " +$"Payment: {result.paymentEarned}");

        CloseDelivery();
    }


    private CheeseInventorySlot FindInventorySlot(FinalResultCheese_Runtime cheese)
    {
        // TODO: Replace this with an InventorySystem lookup method.
        // Your InventorySystem should ideally expose a method such as:
        // GetCheeseSlot(cheese)

        foreach (CheeseButton button in
                 FindObjectsByType<CheeseButton>(FindObjectsSortMode.None))
        {
            if (button.cheeseInventorySlot != null &&
                button.cheeseInventorySlot.finalResultCheeseRuntime == cheese)
            {
                return button.cheeseInventorySlot;
            }
        }

        return null;
    }


    public void CloseDelivery()
    {
        ClearSelection();
        if (ThirdPersonController.Instance.GetComponent<PlayerInput>() != null)
            ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player");
        CursorManager.Instance.LockCursor();
        currentRequest = null;

        deliveryPanel.SetActive(false);

        InventoryUIController.Instance.EndDeliverySelection();
    }


    private void ClearSelection()
    {
        foreach (CheeseButton button in selectedButtons)
        {
            if (button != null)
                button.SetSelected(false);
        }

        selectedItems.Clear();
        selectedButtons.Clear();

        RefreshSelectionUI();
    }
}