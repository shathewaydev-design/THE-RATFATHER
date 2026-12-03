using UnityEngine;
using UnityEngine.UI;
using StarterAssets;
public class RecipeMenuUI : MonoBehaviour
{
    public Button cookButton;

    private IngredientButton selectedMilk;
    private IngredientButton selectedFlavor;
    private IngredientButton selectedActiveIngredient;
    private CheeseRecipeTemplate currentRecipe;//for caching recipe and check if player has selected correct ingredients

    public void SelectIngredient(IngredientButton button)
    {
        switch (button.type)
        {
            case IngredientType.Milk:
                SetSelection(ref selectedMilk, button);
                //button.Setup(inventorySlot.itemData);
                Debug.Log("selectedMilk is "+selectedMilk);
                break;

            case IngredientType.Flavor:
                SetSelection(ref selectedFlavor, button);
                //button.Setup(inventorySlot.itemData);
                Debug.Log("selected Flavor is "+selectedFlavor);
                break;

            case IngredientType.ActiveIngredient:
                SetSelection(ref selectedActiveIngredient, button);
                //button.Setup(inventorySlot.itemData);
                Debug.Log("selectedActiveIngredient is "+selectedActiveIngredient);
                break;
        }

        CheckReady();
    }

    void SetSelection(ref IngredientButton current, IngredientButton newButton)//if ingredientButton is same type, select the new one
    {
        if (current == newButton)
        {
            current.SetActive(false);
            current = null;
            return;
        }

        if (current != null)
            current.SetActive(false);

        current = newButton;
        current.SetActive(true);
    }

    void CheckReady()
    {
        
        bool ready = selectedMilk != null && selectedFlavor != null && selectedActiveIngredient != null;
        //cookButton.interactable = ready;

    }

    public void OnCookPressed()
    {
        //pass reference to Cooking Manager so we can visually replace each ingredient based on selection
        CookingManager.Instance.SetSelectedIngredients(selectedMilk, selectedFlavor, selectedActiveIngredient);

        currentRecipe = CookingManager.Instance.GetMatchingRecipe(CookingManager.Instance.selectedIngredients);//cache this recipe
        if(currentRecipe == null)
        {
            NotificationUIController.Instance.ShowNotification("Invalid recipe");
            return;
        }
        // Valid recipe
        CookingManager.Instance.StartNewCookingSession();
        //cookButton.interactable = false;

        ResetSelections();
    }

    void Start ()
    {
        //cookButton.interactable = false;
        SubscribeToEvents();
    }
    public void ResetSelections()//reset all buttons
{
    if (selectedMilk != null)
    {
        selectedMilk.SetActive(false);
        selectedMilk = null;
    }

    if (selectedFlavor != null)
    {
        selectedFlavor.SetActive(false);
        selectedFlavor = null;
    }

    if (selectedActiveIngredient != null)
    {
        selectedActiveIngredient.SetActive(false);
        selectedActiveIngredient = null;
    }

    //cookButton.interactable = false;
}
    private void SubscribeToEvents()
    {
        if (CookingManager.Instance != null)
        {
            ThirdPersonController.Instance.OnOpenInventory += ResetSelections;
        }
    }
    private void OnDisable()
    {
        if (CookingManager.Instance != null)
        {
            ThirdPersonController.Instance.OnOpenInventory -= ResetSelections;
        }
    }
}