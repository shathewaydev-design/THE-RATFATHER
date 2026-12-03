using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using StarterAssets;
public enum CookingStepType
{
    Milk,
    Flavor,
    Heat,
    Addictive
}

[System.Serializable]
public class CookingStepUI
{
    public CookingStepType stepType;
    public GameObject root;     // container object
    public Animator animator;   // for punch/glow/etc
}
//Keep track of ingredient quality and minigame quality
[Serializable]
public class CookingSessionData
{
    public float ingredientQuality;
    public float minigameQuality;

    public float totalQuality => ingredientQuality + minigameQuality;

    public void Reset()
    {
        ingredientQuality = 0f;
        minigameQuality = 0f;
    }

    public Quality GetQualityTier()
    {
        if (totalQuality >= 60f)
            return Quality.High;

        if (totalQuality > 30f)
            return Quality.Medium;

        return Quality.Low;
    }
}
public class CookingManager : MonoBehaviour, IInteractable
{
    public static CookingManager Instance;
    public CookingSessionData session = new CookingSessionData();

    [Header("Camera")]
    public CinemachineCamera playerCamera;
    public CinemachineCamera mainCamera;
    public CinemachineCamera cookingPotCamera;
    public Transform cookingPot;//view cooking pot
    [SerializeField] private GameObject cookingPotGeo;// cooking pot
    private Vector3 savedMainCameraPosition;
    private Quaternion savedMainCameraRotation;

    [Header("Player")]
    public GameObject player;//playerCameraRoot
    public GameObject playerGeo;//player Geo
    public GameObject playerFollowCamera;//cinemachine

    
    [Header("UI Steps")]
    public List<CookingStepUI> steps;
    private int currentStepIndex = -1;

    [Header("Input")]
    private bool playerInRange = false;
    bool hasInteracted = false;
    public List<IngredientButton> selectedIngredients = new List<IngredientButton>();//store selected ingredients that are selected when player click on IngredientButton.
    public List<CheeseButton> selectedCheeses = new List<CheeseButton>();//store selected cheeses that are selected when player click on CheeseButton.
    public List<CheeseRecipeTemplate> allRecipes;//all cheese recipes
    private CheeseRecipeTemplate currentRecipe;

    public IngredientButton selectedMilk { get; private set; }
    public IngredientButton selectedFlavor { get; private set; }
    public IngredientButton selectedActiveIngredient { get; private set; }

    [Header("UI")]
    public Animator promptAnimator;

    public Image holdProgressBar;
    [SerializeField] private GameObject inventoryBigPanel;
    public GameObject recipeMenu;
    public GameObject ingredientInventoryPanel;
    [SerializeField] private GameObject cookButtonUI;
    [SerializeField] private GameObject exitCookingModeUI;
    [SerializeField] private CookingQualityUI cookingQualityUI;//Location CookingPot>3DCanvas Total Quality
    [Header("VFX/SFX")]
    [SerializeField] private GameObject cookingPotVFX;

    public static event Action<FinalResultCheese_Runtime> OnCheeseCrafted;
    
    private void Awake()//this is necessary to avoid bugs
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cookingPotGeo.SetActive(true);
        SubscribeToEvents();
        mainCamera.Priority = 10;
        cookingPotCamera.Priority = 0;
    }

    // Update is called once per frame
    void Update()
    {

        // if(thirdPersonController.stopInteract.WasPressedThisFrame())
        // {
        //     ExitCookingMode();
        // }

        
    }

    public void Interact()//runs when player press E to interact
    {
        hasInteracted = true;
        EnterCookingMode();
        ShowRecipeMenu();
    }
    public void EnterCookingMode()
    {
        UpdatePrompt();
        // HidePrompt();
        //reset ingredient button
        foreach (IngredientButton ingredient in selectedIngredients)
        {
            ingredient.ResetSelectionBool();
            Debug.Log("Reset bool");
        }
        selectedIngredients.Clear();

        inventoryBigPanel.SetActive(true);
        cookButtonUI.SetActive(true);
        playerGeo.SetActive(false);

        inventoryBigPanel.SetActive(true);
        exitCookingModeUI.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Cooking");
        //swap camera to cooking pot camera
        mainCamera.Priority = 0;
        cookingPotCamera.Priority = 10;
    
    } 

    public void ExitCookingMode()
    {
        
        //reset ingredient button
        foreach (IngredientButton ingredient in selectedIngredients)
        {
            ingredient.ResetSelectionBool();
            Debug.Log("Reset bool");
        }
        selectedIngredients.Clear();
        playerGeo.SetActive(true);

        exitCookingModeUI.SetActive(false);
        //swap camera back to player camera
        mainCamera.Priority = 10;
        cookingPotCamera.Priority = 0;
        
        ResetSteps();
        ResetUI();
    /*//////UI//////
        recipeMenu.SetActive(false);
        ingredientInventoryPanel.SetActive(false);
        inventoryBigPanel.SetActive(false);
        cookButtonUI.SetActive(false);*/

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player");
    }
    private void ClearSelectedIngredients()
    {
        selectedIngredients.Clear();
    }
    private void ClearSelectedCheeses()
    {
        selectedCheeses.Clear();
    }
    

    // ---------- FLOW ----------
    private void SetStep(int newIndex)
    {
        if (newIndex < 0 || newIndex >= steps.Count) return;

        int previousIndex = currentStepIndex;
        currentStepIndex = newIndex;

        for (int i = 0; i < steps.Count; i++)
        {
            var step = steps[i];

            if (i < currentStepIndex)
            {
                // Completed
                step.root.SetActive(false);
                step.animator.SetTrigger("Completed");
            }
            else if (i == currentStepIndex)
            {
                // Active
                step.root.SetActive(true);
                step.animator.SetTrigger("Activate");
            }
            else
            {
                // Upcoming
                step.root.SetActive(false);
                step.animator.SetTrigger("Idle");
            }
        }
        UpdatePrompt();
        
        // Optional: animate previous step losing focus
        // if (previousIndex >= 0 && previousIndex < steps.Count)
        // {
        //     steps[previousIndex].animator.SetTrigger("Idle");
        // }
    }
    public void ShowRecipeMenu()
    {
        recipeMenu.SetActive(true);
        ingredientInventoryPanel.SetActive(true);
    }

    public void StartPourMilk()
    {
        ingredientInventoryPanel.SetActive(false);
        inventoryBigPanel.SetActive(false);

        SoundManager.Instance.PlayUISound(SoundManager.Instance.dropIngredients);   
        SetStep(0);
    }

    public void StartFlavor()
    {
        
        SetStep(1);
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Mouse");
    }

    public void StartHeat()
    {
        
        SetStep(2);
    }

    public void StartAddictive()
    {
        
        SetStep(3);
        cookingQualityUI.TurnOnTotalQualityPanel();
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Cooking");
    }

    public void FinishCooking()
    {
        Debug.Log("COOK BUTTON CLICKED");
        cookingQualityUI.TurnOffTotalQualityPanel();
        CheckRecipe();
        
    }
/////REPLACE VISUALS WHEN SELECTING INGREDIENTS////
    public void SetSelectedIngredients(IngredientButton milk, IngredientButton flavor, IngredientButton active)
    {
        selectedMilk = milk;
        selectedFlavor = flavor;
        selectedActiveIngredient = active;
    }
/////COOKING QUALITY CALCULATOR////

    public void StartNewCookingSession()
    {
        session.Reset();
        CalculateIngredientQuality();
        cookingQualityUI.UpdateQuality(session.totalQuality, 0f);
        StartPourMilk();
    }

    public void AddMinigameQuality(float amount)
    {
        session.minigameQuality += amount;
        ShowQualityFeedback(amount);
    }

    public void ShowQualityFeedback(float amount)
    {
        //this will be moved to a script that handles UI later
        if(cookingQualityUI != null)
        {
            cookingQualityUI.UpdateQuality(session.totalQuality, amount);
            
        }
        Debug.Log($"+{amount} Quality!");
    }

    public void CalculateIngredientQuality()
    {
        session.ingredientQuality = 0f;

        foreach (IngredientButton ingredient in selectedIngredients)
        {
            session.ingredientQuality += ingredient.inventorySlot.itemData.ingredientQuality;
        }

        //qualityUI.UpdateQuality(session.TotalQuality);
    }
    
/////CHEESE RECIPES AND CRAFTING CHEESE////
    
    public CheeseRecipeTemplate GetMatchingRecipe(List<IngredientButton> selectedIngredients)
    //This method checks the selected ingredients against all recipes to find a match. 
    //It returns the matching recipe .
    {
        List<CheeseIngredientData> selectedData = new List<CheeseIngredientData>();

        foreach (IngredientButton ingredient in selectedIngredients)
        {
            selectedData.Add(ingredient.inventorySlot.itemData);
            //inside IngredientButton, there is a reference to the InventorySlot, 
            // which contains the CheeseIngredientData. we need to extract the CheeseIngredientData 
            // from each selected ingredient to compare with the recipes.
        }

        foreach (CheeseRecipeTemplate recipe in allRecipes)
        {
            if (RecipeMatches(recipe.requiredIngredients, selectedData))
            {
                return recipe;
            }
        }

        return null;
    }
    private bool RecipeMatches(List<CheeseIngredientData> recipeIngredients,
    List<CheeseIngredientData> selectedIngredients)
    {
        if (recipeIngredients.Count != selectedIngredients.Count)
            return false;

        foreach (CheeseIngredientData ingredient in recipeIngredients)
        {
            if (!selectedIngredients.Contains(ingredient))
                return false;
        }

        return true;
    }
    public void CheckRecipe()//check for valid recipe, then give player cheese
    {
        currentRecipe = GetMatchingRecipe(selectedIngredients);//cache this recipe
        
        if (currentRecipe == null)
        {
            Debug.Log("Invalid recipe");
            return;
        }
        
        //ResetUI();
        ResetSteps();
        //Play VFX
        cookingPotVFX.SetActive(true);
        Animator animator = cookingPotVFX.GetComponent<Animator>();
        animator.SetTrigger("StartVFX");//put animation event at the end of animation
        //after animation finishes, runs CraftCheese()
    }
    public void CraftCheese()//CookingManager checks if the selected ingredients match any recipe, 
    // if it does, it gives the player the resulting cheese.
    {
        if (currentRecipe == null)
        {
            Debug.LogWarning("No recipe cached");
            return;
        }

        FinalResultCheese_Runtime craftedCheese = new FinalResultCheese_Runtime(currentRecipe.resultCheese, session.GetQualityTier());
        GivePlayerCheese(craftedCheese);
        
        //GivePlayerCheese(currentRecipe.resultCheese);
        NotificationUIController.Instance.ShowNotification($"{currentRecipe.resultCheese.cheeseName} is added");
        //show UI notification then remove the cached selectedIngredients
        foreach (IngredientButton ingredient in selectedIngredients)
        {
            ingredient.RemoveIngredient();
        }
        Debug.Log("Crafted: " + currentRecipe.resultCheese.cheeseName);

        ExitCookingMode();
        currentRecipe = null;
    }
    
    // public void GivePlayerCheese(FinalResultCheese cheese)
    // {
    //     InventorySystem.Instance.AddFinalCheese(cheese);
    // }
    public void GivePlayerCheese(FinalResultCheese_Runtime cheese)
    {
        InventorySystem.Instance.AddFinalCheese(cheese);
        OnCheeseCrafted?.Invoke(cheese);//notify slumps level manager->for tutorial
    }


/////UI ONLY////
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            UpdatePrompt();
            // if(promptAnimator != null)
            // {
            //     promptAnimator.SetBool("UIappeared", true);
                //promptAnimator.SetTrigger("UIappearing");
                
            //}


            //Debug.Log("Hold E to extract sample"); // Replace with UI later
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            hasInteracted = false;
            //currentHoldTime = 0f;
            UpdatePrompt();
            //HidePrompt();
        }
    }
    void UpdatePrompt()
    {
        bool shouldShow = playerInRange && !hasInteracted;

        promptAnimator.SetBool("UIappeared", shouldShow);
        if(!shouldShow)
        {
            promptAnimator.SetTrigger("UIdisappearing");
        }
        
    }
    void ResetUI()
    {
        //////UI//////
        recipeMenu.SetActive(false);
        ingredientInventoryPanel.SetActive(false);
        inventoryBigPanel.SetActive(false);
        cookButtonUI.SetActive(false);
    }
    
    private void ResetSteps()
    {
        currentStepIndex = -1;

        foreach (var step in steps)
        {
            step.root.SetActive(false);
        }
    }
    private void SubscribeToEvents()
    {
        if (ThirdPersonController.Instance != null)
        {
            ThirdPersonController.Instance.OnStopInteract += ExitCookingMode;
            ThirdPersonController.Instance.OnOpenInventory += ClearSelectedIngredients;
            ThirdPersonController.Instance.OnOpenInventory += ClearSelectedCheeses;
        }
    }
    private void OnDestroy()
    {
        if (ThirdPersonController.Instance != null)
        {
            ThirdPersonController.Instance.OnStopInteract -= ExitCookingMode;
            ThirdPersonController.Instance.OnOpenInventory -= ClearSelectedIngredients;
            ThirdPersonController.Instance.OnOpenInventory -= ClearSelectedCheeses;
        }
    }
}
