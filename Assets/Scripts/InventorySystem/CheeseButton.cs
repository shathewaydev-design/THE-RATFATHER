using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CheeseButton : MonoBehaviour
{
    //public IngredientType type;
    public Image highlight;

    public CheeseInventorySlot cheeseInventorySlot;
    //this locally stores cheeseinventory slot data/cheese data.

    private InventorySystem inventorySystem;
    private bool isSelected = false;

    void Start()
    {
        inventorySystem = InventorySystem.Instance;
    }
    
    public void OnClick()
    {
        if (InventoryUIController.Instance.isDeliveryMode)
        {
            DeliveryUIController.Instance.ToggleCheeseSelection(this);
            return;
        }
        if (isSelected)//deselect
        {
            isSelected = false;
            // HIDE INFO PANEL
            InventoryUIController.Instance.HideCheeseInfo();
            ClearSelectedCheese();
        }
        else//select
        {
            // SHOW INFO PANEL
            // Deselect previously selected cheese buttons.
            foreach (CheeseButton button in InventoryUIController.Instance.selectedCheeses)
            {
                button.SetSelected(false);
            }

            InventoryUIController.Instance.selectedCheeses.Clear();

            isSelected = true;

            InventoryUIController.Instance.ShowCheeseInfo(cheeseInventorySlot.finalResultCheeseRuntime);

            CacheSelectedCheese();
        }
        // if (CheeseAbilitySystem.Instance.selectedCheese.Contains(this))
        // {
        //     CheeseAbilitySystem.Instance.selectedCheese.Remove(this);
        //     //if player click on the same cheese button, deselect it and remove from selected cheeses list; 
        //     //SetActive(false);
        // }
        // else
        // {
        //     CheeseAbilitySystem.Instance.selectedCheese.Clear(); // if single select
        //     CheeseAbilitySystem.Instance.selectedCheese.Add(this);//cacheSelectedCheese
        //     //SetActive(true);
        // }

        InventoryUIController.Instance.UpdateUseButton();
    }
    public void CacheSelectedCheese()
    {
        
        InventoryUIController.Instance.selectedCheeses.Add(this);
        //initialize the use button with the selected cheese;this
        
    }
    public void ClearSelectedCheese()
    {
        InventoryUIController.Instance.selectedCheeses.Remove(this);//initialize the use button with the selected cheese;this
    }
    
    // public void RemoveIngredient()
    // {
    //     inventorySystem.RemoveIngredientItem(this.inventorySlot.itemData, 1);
    // }
    // private void ReplaceCheeseOfSameSelection()
    // {
    //     List<CheeseButton> selected = CookingManager.Instance.selectedCheeses;

    //     CheeseButton cheeseToRemove = null;

    //     foreach (CheeseButton cheese in selected)
    //     {
    //         if (cheese.type == type)
    //         {
    //             cheeseToRemove = cheese;
    //             break;
    //         }
    //     }

    //     if (cheeseToRemove != null)
    //     {
    //         //cheeseToRemove.isSelected = false;

    //         selected.Remove(cheeseToRemove);
    //     }
    // }

    public void SetActive(bool isSelected)
    {
        highlight.enabled = isSelected;
    }
    public void SetSelected(bool selected)
    {
        isSelected = selected;

        if (highlight != null)
            highlight.enabled = selected;
    }
        
}