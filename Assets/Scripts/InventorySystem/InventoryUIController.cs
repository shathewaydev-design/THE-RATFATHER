using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using StarterAssets;

public class InventoryUIController : MonoBehaviour
{
    public static InventoryUIController Instance;
    
    [SerializeField] private GameObject inventoryBigPanel;
    [SerializeField] private GameObject ingredientInventoryPanel;
    [SerializeField] private GameObject cheeseInventoryPanel;
    public GameObject useButton;//ref to use button to pass to cheese button
    
    public bool isOpen = false;
    [Header("Input")]
    public List<CheeseButton> selectedCheeses = new List<CheeseButton>();//store selected cheeses that are selected when player click on CheeseButton.
    [SerializeField] private UI_ItemInfoPanel itemInfoPanel;//data for more details textBox 
    [Header("Selling/Consuming")]
    public bool isSelling = false;
    public bool isConsuming = true;
    [Header("Cheese Delivery")]
    public bool isDeliveryMode = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        inventoryBigPanel.SetActive(isOpen);
        ingredientInventoryPanel.SetActive(isOpen);
        cheeseInventoryPanel.SetActive(isOpen);
        ThirdPersonController.Instance.OnOpenInventory += ToggleInventory;
    }
    void Update()
    {
        
  
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;
        itemInfoPanel.Hide();

        inventoryBigPanel.SetActive(isOpen);
        Debug.Log(
        $"ToggleInventory CALLED | " +
        $"Object: {gameObject.name} | " +
        $"Instance ID: {GetInstanceID()} | " +
        $"Frame: {Time.frameCount} | " +
        $"IsOpen: {isOpen}");
        //ingredientInventoryPanel.SetActive(isOpen);

        //play inventory Sounds
        SoundManager.Instance.PlayUISound(SoundManager.Instance.toggleInventory);

        if(isOpen)//close everything
        {
            OpenIngredientInventory();
        }
        else
        {   
            ingredientInventoryPanel.SetActive(false);
            cheeseInventoryPanel.SetActive(false);
            
            ClearCheeseSelection();
        }

        // if (!isOpen)//hides use button
        // {
        //     ClearCheeseSelection();
        // }

        if (isOpen)
        {
            CursorManager.Instance.UnlockCursor();
        }
        else
        {
            DialogueManager dialogueManager = DialogueManager.Instance;
            if(dialogueManager != null)
            {
                if (DialogueManager.Instance.GetIsDialogueActive())
                {
                    CursorManager.Instance.UnlockCursor();
                    Debug.Log("InventoryUIController: Dialogue is active, cursor unlocked.");
                }
            }
            else
            {
                CursorManager.Instance.LockCursor();
            }
        }
    }
    public void OpenIngredientInventory()
    {
        ClearCheeseSelection();

        ingredientInventoryPanel.SetActive(true);
        cheeseInventoryPanel.SetActive(false);

        itemInfoPanel.Hide();//hide info panel
    }
    public void OpenCheeseInventory()
    {
        ClearCheeseSelection();

        ingredientInventoryPanel.SetActive(false);
        cheeseInventoryPanel.SetActive(true);

        itemInfoPanel.Hide();
    }

    public void IsSellingCheese()
    {
        isSelling = true;

        isConsuming = false;
        UseButton useButtonScript = useButton.GetComponent<UseButton>();
        useButtonScript.UpdateButtonText();
    }
    public void IsConsumingCheese()
    {
        isSelling = false;
        isConsuming = true;
        UseButton useButtonScript = useButton.GetComponent<UseButton>();
        useButtonScript.UpdateButtonText();
    }
    public void OpenInventoryForDelivery()
    {
        isDeliveryMode = true;

        if (!isOpen)
            ToggleInventory();

        OpenCheeseInventory();

        // Hide the normal Eat/free sample button.
        useButton.SetActive(false);
    }


    public void EndDeliverySelection()
    {
        isDeliveryMode = false;

        if (isOpen)
            ToggleInventory();

        ClearCheeseSelection();

        IsConsumingCheese();
    }
    public void UpdateUseButton()
    //initialize the use button with the selected cheese; 
    // this is called in CheeseButton when player selects a cheese
    {
        if (isDeliveryMode)
        {
            useButton.SetActive(false);
            return;
        }
        useButton.SetActive(selectedCheeses.Count > 0);
        //only show use button when there is a selected cheese
        //or there is a cheese to use

        if (selectedCheeses.Count > 0)
        {
            UseButton useButtonScript = useButton.GetComponent<UseButton>();
            useButtonScript.isSelling = isSelling;
            useButtonScript.isConsuming = isConsuming;
            useButtonScript.UpdateButtonText();
            useButtonScript.cheeseButtonRef = selectedCheeses[0];//pass the reference of the selected cheese button to the use button
            //note about this: if we want to support multiple cheese selection in the future, 
            // we can modify the use button to handle multiple cheeses instead of just one;
        }
        
    }
    public void ApplyEffect()//this will be redone later when we have an effect system, then this pass the data to that script later
    {
        UseButton useButtonScript = useButton.GetComponent<UseButton>();
        // useButtonScript.cheeseButtonRef.cheeseInventorySlot.finalCheeseData.grantsDoubleJump
        // Double jump
        // if (useButtonScript.cheeseButtonRef.cheeseInventorySlot.finalCheeseData.grantsDoubleJump)
        // {
        //     ThirdPersonController.Instance.EnableDoubleJump();
        //     ThirdPersonController.Instance.canDoubleJump = true;
        // }
    }
    private void ClearCheeseSelection()
    {
        selectedCheeses.Clear();

        useButton.SetActive(false);
    }
    public void ShowIngredientInfo(CheeseIngredientData data)
    //for more details TextBox
    {
        itemInfoPanel.ShowIngredient(data);
    }
    public void HideIngredientInfo()
    //for more details TextBox
    {
        itemInfoPanel.Hide();
    }
    public void ShowCheeseInfo(FinalResultCheese_Runtime data)
    //for more details TextBox
    {
        itemInfoPanel.ShowCheese(data);
    }
    public void HideCheeseInfo()
    //for more details TextBox
    {
        itemInfoPanel.Hide();
    }
    private void OnDestroy()
    {
        if (ThirdPersonController.Instance == null) return;

        ThirdPersonController.Instance.OnOpenInventory -= ToggleInventory;
    }
}