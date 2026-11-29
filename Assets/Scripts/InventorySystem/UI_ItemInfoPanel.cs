using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI_ItemInfoPanel : MonoBehaviour
{
    public GameObject itemInfoPanelGameObject;

    public Text nameText;
    public Text rarityText;
    public Text descriptionText;

    // Optional fields (hidden for ingredients)
    public GameObject basePriceContainer;
    public Text basePriceText;

    public GameObject effectContainer;
    public Text effectText;

    public GameObject qualityContainer;
    public Text qualityText;
    // Optional fields (hidden for cheese)
    public GameObject ingredientTypeContainer;
    public Text ingredientTypeText;

    public void ShowIngredient(CheeseIngredientData data)
    {
        itemInfoPanelGameObject.SetActive(true);

        nameText.text = data.ingredientName;
        rarityText.text = data.ingredientRarity.ToString();
        descriptionText.text = data.description;
        ingredientTypeText.text = data.type.ToString();
        qualityText.text = data.ingredientQuality.ToString();
        //Show fields relevant to ingredients
        ingredientTypeContainer.SetActive(true);
        qualityContainer.SetActive(true);

        // Hide fields not used by ingredients
        basePriceContainer.SetActive(false);
        effectContainer.SetActive(false);
        
    }
    public void ShowCheese(FinalResultCheese_Runtime data)
    {
        itemInfoPanelGameObject.SetActive(true);

        nameText.text = data.finalResultCheese.cheeseName;
        rarityText.text = data.finalResultCheese.cheeseRarity.ToString();
        descriptionText.text = data.finalResultCheese.description;
        basePriceText.text = data.finalResultCheese.basePrice.ToString();
        qualityText.text = data.quality.ToString();
        //Show fields relevant to cheese
        effectContainer.SetActive(true);
        basePriceContainer.SetActive(true);
        qualityContainer.SetActive(true);
        // Hide fields not used by cheese
        ingredientTypeContainer.SetActive(false);
        
        
    }
    public void Hide()
    {
        itemInfoPanelGameObject.SetActive(false);
    }
}