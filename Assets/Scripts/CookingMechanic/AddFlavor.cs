using System.Collections;
using UnityEngine;

public class AddFlavor : MonoBehaviour
{
    [SerializeField] private GameObject flavorObject; 
    [SerializeField] private GameObject spawnPoint; 
    [Header("Flavor Visuals")]
    [SerializeField] private GameObject cashewVisual;

    void OnEnable()
    {
        flavorObject.transform.position = spawnPoint.transform.position;
        flavorObject.transform.rotation = spawnPoint.transform.rotation;
        UpdateFlavorVisual();
    }
    void UpdateFlavorVisual()
    {
        cashewVisual.SetActive(false);

        var selectedFlavor = CookingManager.Instance.selectedFlavor;

        if (selectedFlavor == null) return;

        switch (selectedFlavor.inventorySlot.itemData.itemID)
        {
            case "cashew":
                cashewVisual.SetActive(true);
                break;

        }
    }

}