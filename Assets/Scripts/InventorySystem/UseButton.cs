using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;
public enum UseButtonMode
{
    Consume,
    Sell,
    FreeSample
}

public class UseButton : MonoBehaviour
{

    public static Func<FinalResultCheese_Runtime, bool> OnSellAttempt;

    //this script is for the use button that appears when player selects a cheese; 
    // it allows player to consume the cheese or sell it to NPC
    //public static UseButton Instance;
    public CheeseButton cheeseButtonRef;//ref to the cheese button 
    public IngredientButton ingredientButtonRef;//ref to the cheese button 

    [SerializeField] private TMP_Text useButtonText; // Reference to the Text component of the button

    [Header("Selling/Consuming/Free Sample")]
    public bool isSelling = false;
    public bool isConsuming = true;
    [SerializeField] private UseButtonMode currentMode = UseButtonMode.Consume;

    WithdrawalMechanic withdrawalMechanicScript = WithdrawalMechanic.Instance;

    // private void Awake()//this is necessary to avoid bugs
    // {
    //     if (Instance == null)
    //         Instance = this;
    //     else
    //         Destroy(gameObject);

    // }

    // void Start()
    // {
        // Set the initial text of the button based on the current state
        //UpdateButtonText();
        
    //}
    
    public void UseButtonInteracted()
    {
        switch (currentMode)
        {
            case UseButtonMode.Consume:
                ConsumeCheese();
                break;

            case UseButtonMode.Sell:
                SellCheese();
                break;

            case UseButtonMode.FreeSample:
                GiveFreeSample();
                break;
        }
    }
    
    void ConsumeCheese()
    {
        InventorySystem inventorySystem = InventorySystem.Instance;
        if (cheeseButtonRef != null && cheeseButtonRef.cheeseInventorySlot != null)
        {
            CheeseInventorySlot cheeseSlot = cheeseButtonRef.cheeseInventorySlot;
            if (cheeseSlot.quantity > 0)
            {
                
                FinalResultCheese_Runtime cheeseData = cheeseSlot.finalResultCheeseRuntime;

                // Check if the player is allowed to consume this cheese.
                bool canConsume = CheeseAbilitySystem.Instance.TryConsumeCheese(cheeseData);
                if(canConsume)
                {
                    if(withdrawalMechanicScript != null)
                    {
                        WithdrawalMechanic.Instance.EatCheese(cheeseSlot.finalResultCheeseRuntime.finalResultCheese.cheeseRarity);
                        Debug.Log("Used cheese: " + cheeseSlot.finalResultCheeseRuntime.finalResultCheese.cheeseRarity);
                    }
                    
                    inventorySystem.RemoveFinalCheese(cheeseSlot.finalResultCheeseRuntime, 1);
                    // HIDE INFO PANEL
                    InventoryUIController.Instance.HideCheeseInfo();
                    InventoryUIController.Instance.useButton.SetActive(false);
                    // After using the cheese, you might want to refresh the UI or perform other actions
                }
                    
            }
            
            
        }
    }
    void SellCheese()
    {
        InventorySystem inventorySystem = InventorySystem.Instance;
        if (cheeseButtonRef != null && cheeseButtonRef.cheeseInventorySlot != null)
        {
            CheeseInventorySlot cheeseSlot = cheeseButtonRef.cheeseInventorySlot;
            if (cheeseSlot.quantity > 0)
            // Consume the cheese (can add more logic here, e.g., apply effects to the player)
            {

                // check npc preference by triggering event
                bool canSell = OnSellAttempt != null && OnSellAttempt.Invoke(cheeseSlot.finalResultCheeseRuntime);

                if (canSell)
                {
                    inventorySystem.RemoveFinalCheese(cheeseSlot.finalResultCheeseRuntime, 1); // successful sell? remove cheese

                    int newPrice = cheeseSlot.finalResultCheeseRuntime.finalResultCheese.basePrice;

                    //newPrice = 75; // FOR PLAYTESTING PLACEHOLDER

                    // if there are selling buffs, can set here w new int!
                    // new func to grab from npc_prof?

                    UIManager_New.Instance.UpdateCurrency();

                    inventorySystem.AddToCurrency(newPrice); // succesful sell? give player money

                    //Debug.Log("Added to currency: " + (cheeseSlot.finalCheeseData.basePrice + 100));

                    //Debug.Log("Sold cheese: " + cheeseSlot.finalCheeseData.cheeseName);

                }
                else
                {
                    Debug.Log("NPC will not purchase this cheese!");

                    // now access dialogue manager, at least to trigger a new fail node
                }

                //cheeseSlot.finalCheeseData.stability;
                //the stability enum is from FinalResultCheese script that lives on CheeseInventory

                //InventoryUIController.Instance.ApplyEffect();
                //DialogueManager_New.Instance.ResumeDialogue(true);//continue dialogue


                //UIManager.Instance.ToggleSellScreen();
                //Cursor.visible = true;
                //Cursor.lockState = CursorLockMode.None;


                //inventorySystem.RemoveFinalCheese(cheeseSlot.finalCheeseData, 1);

                // After using the cheese, you might want to refresh the UI or perform other actions    
            }

            // HIDE INFO PANEL
            InventoryUIController.Instance.HideCheeseInfo();
            InventoryUIController.Instance.IsConsumingCheese();

            InventoryUIController.Instance.ToggleInventory();

            InventoryUIController.Instance.useButton.SetActive(false);
            

        }
    }
    private void GiveFreeSample()
    {
        if (cheeseButtonRef == null || cheeseButtonRef.cheeseInventorySlot == null)
            return;

        CheeseInventorySlot cheeseSlot = cheeseButtonRef.cheeseInventorySlot;

        if (cheeseSlot.quantity <= 0)
            return;

        FinalResultCheese_Runtime cheese = cheeseSlot.finalResultCheeseRuntime;

        if (cheese == null)
            return;

       

        // A free sample is handed over->consume 1 cheese.
        // This happens whether the NPC accepts or rejects it.
        InventorySystem.Instance.RemoveFinalCheese(cheese, 1);

        // Reset the button to its normal behavior.
        SetUseButtonMode(UseButtonMode.Consume);

        // Close the cheese information UI and inventory.
        InventoryUIController.Instance.HideCheeseInfo();
        InventoryUIController.Instance.ToggleInventory();
        InventoryUIController.Instance.useButton.SetActive(false);

        // Submit the cheese to DialogueManager for evaluation.
        DialogueManager.Instance.SubmitFreeSample(cheese);
    }
    public void SetUseButtonMode(UseButtonMode mode)
    {
        currentMode = mode;
        UpdateButtonText();
    }

    public void UpdateButtonText()
    {
        switch (currentMode)
        {
            case UseButtonMode.Consume:
                useButtonText.text = "Eat";
                break;

            case UseButtonMode.Sell:
                useButtonText.text = "Sell";
                break;

            case UseButtonMode.FreeSample:
                useButtonText.text = "Give Sample";
                break;
        }
    }

    
    
    
    
}