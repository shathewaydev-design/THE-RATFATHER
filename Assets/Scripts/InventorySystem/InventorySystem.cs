using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;

public class InventorySystem : MonoBehaviour, IDataPersistence
{
    public static InventorySystem Instance;
    public List<InventorySlot> ingredientInventory = new();//test new system; inventory
    public List<CheeseInventorySlot> cheeseInventory = new();//cheese inventory
    [SerializeField] private UI_Inventory UIinventory;//for ingredients
    [SerializeField] private UI_CheeseInventory UIcheeseInventory;//for cheese
    private Dictionary<CheeseIngredientData, int> inventory = new Dictionary<CheeseIngredientData, int>();

    public static event Action<CheeseIngredientData, FinalResultCheese> OnInventoryChange; // soph added
    public static event Action OnCurrencyChange; // soph added

    private float currencyInInventory = 0f;
    public IReadOnlyDictionary<CheeseIngredientData, int> Inventory => inventory; // so inventory can be read for quest requirements, etc.
    //this is like creating new definition in a dictionary, then put them in pages

    //this is for saving and loading data
    [SerializeField] private IngredientDatabase ingredientDatabase;
    [SerializeField] private CheeseDatabase cheeseDatabase;
    void Awake()
    {
        // Singleton pattern (simple version); avoid duplicates
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        RefreshIngredientUI();
        RefreshCheeseUI();
        currencyInInventory = 0f;
    }


    public float GetCurrency() // soph added
    {
        return currencyInInventory;
    }

    public void AddToCurrency(float amount) // soph added
    {
        currencyInInventory += amount;
        OnCurrencyChange?.Invoke();
    }

    public void SubtractFromCurrency(float amount) // soph added
    {
        if (currencyInInventory - amount < 0)
        {
            currencyInInventory = 0;
            return;
        }
        currencyInInventory -= amount;
        OnCurrencyChange?.Invoke();
    }

    public void AddItem(CheeseIngredientData item)
    {
        //ContainsKey() is a Dictionary method; 
        // this checks if the data from ScriptableObject is added to the dictionary, 
        //if yes, count up, i.e. 1 cowMilk ingredient (already in inventory) + 1 cowMilk = 2 cowMilk
        // if not adds data 

        if (inventory.ContainsKey(item))
        {
            inventory[item]++;
        }
        else
        {
            inventory.Add(item, 1);
        }

        OnInventoryChange?.Invoke(item, null); // soph added!! null my NOT be the right way to go

        //Debug.Log(item.ingredientName + " added. Total: " + inventory[item]);
    }

    public void RemoveItem(CheeseIngredientData item) // removing an item (soph added for quest completion)
    {

        CheeseIngredientData foundKey = null; // need to find by name, not by entire data reference

        foreach (var key in inventory.Keys)
        {
            if (key.ingredientName == item.ingredientName)
            {
                foundKey = key;
                break;
            }
        }

        if (foundKey == null)
        {
            //Debug.LogWarning("Item not found in inventory: " + item.ingredientName);
            return;
        }


        if (inventory.ContainsKey(foundKey) && inventory[foundKey] <= 1)
        {
            inventory.Remove(foundKey);
        }
        else
        {
            inventory[foundKey]--;

        }

        OnInventoryChange?.Invoke(item, null); // soph added

        //Debug.Log(foundKey.ingredientName + " removed.");

    }


    public int GetItemCount(CheeseIngredientData item)
    {
        return inventory.ContainsKey(item) ? inventory[item] : 0;
    }


/// Add and remove ingredients that make the cheese
    public void AddIngredientItem(CheeseIngredientData item, int amount = 1)
    {
        int remaining = amount;

        // fill existing stacks first
        foreach (InventorySlot slot in ingredientInventory)
        {
            if (slot.itemData == item && !slot.IsFull())
            {
                int spaceLeft = item.maxStack - slot.quantity;

                int amountToAdd = Mathf.Min(spaceLeft, remaining);

                slot.quantity += amountToAdd;

                remaining -= amountToAdd;

                if (remaining <= 0)
                {
                    RefreshIngredientUI();
                    return;
                }
            }
        }

        // create new stacks if needed
        while (remaining > 0)
        {
            int amountToAdd = Mathf.Min(item.maxStack, remaining);

            InventorySlot newSlot =
                new InventorySlot(item, amountToAdd);

            ingredientInventory.Add(newSlot);

            remaining -= amountToAdd;
        }

        RefreshIngredientUI();
        OnInventoryChange?.Invoke(item, null); // soph added

        //Debug.Log($"Added {item.ingredientName}");
    }

    public void RemoveIngredientItem(CheeseIngredientData item, int amount = 1)
    {
        int remaining = amount;

        for (int i = ingredientInventory.Count - 1; i >= 0; i--)//check every item inside the inventorySlot
        //if the item data matches the one we want to remove, check if the quantity is enough to remove, 
        // if yes, keep removing from the stacks until 1. then remove from the list
        {
            InventorySlot slot = ingredientInventory[i];

            if (slot.itemData == item)
            {
                if (slot.quantity > remaining)
                {
                    slot.quantity -= remaining;
                    break;
                }
                else
                {
                    remaining -= slot.quantity;
                    ingredientInventory.RemoveAt(i);
                }
            }

            if (remaining <= 0)
                break;
        }

        RefreshIngredientUI();
        OnInventoryChange?.Invoke(item, null); // soph added
    }
    /// Add and remove final result cheese
    public void AddFinalCheese(FinalResultCheese_Runtime cheese, int amount = 1)
    {
        int remaining = amount;

        // fill existing stacks first
        foreach (CheeseInventorySlot slot in cheeseInventory)
        {
            bool sameCheese =
                slot.finalResultCheeseRuntime.finalResultCheese == cheese.finalResultCheese &&
                slot.finalResultCheeseRuntime.quality == cheese.quality;
            //check if the [quality] of FinalResultCheese_Runtime (being added from minigame/quest) is the same (quality) with FinalResultCheese (inside inventory)
            //check if the same cheese
            //if yes, increase stack
            //if no, create new stack
            if (sameCheese && !slot.IsFull())
            {
                int spaceLeft = cheese.finalResultCheese.maxStack - slot.quantity;

                int amountToAdd = Mathf.Min(spaceLeft, remaining);

                slot.quantity += amountToAdd;

                remaining -= amountToAdd;

                if (remaining <= 0)
                {
                    RefreshCheeseUI();
                    OnInventoryChange?.Invoke(null, cheese.finalResultCheese);
                    return;
                }
            }
        }

        // create new stacks if needed
        while (remaining > 0)
        {
            int amountToAdd = Mathf.Min(cheese.finalResultCheese.maxStack, remaining);

            CheeseInventorySlot newSlot =
                new CheeseInventorySlot(cheese, amountToAdd);

            cheeseInventory.Add(newSlot);

            remaining -= amountToAdd;
        }

        RefreshCheeseUI();
        OnInventoryChange?.Invoke(null, cheese.finalResultCheese); // soph added

        //Debug.Log($"Added {item.ingredientName}");
    }
    public bool ContainsCheese(FinalResultCheese_Runtime cheese)
    {
        foreach (CheeseInventorySlot slot in cheeseInventory)
        {
            if (slot.finalResultCheeseRuntime.finalResultCheese == cheese.finalResultCheese
                && slot.finalResultCheeseRuntime.quality == cheese.quality)
            {
                return true;
            }
        }

        return false;
    }


    public void RemoveFinalCheese(FinalResultCheese_Runtime cheese, int amount = 1)
    {
        int remaining = amount;

        for (int i = cheeseInventory.Count - 1; i >= 0; i--)//check every item inside the inventorySlot
        //if the item data matches the one we want to remove, check if the quantity is enough to remove, 
        // if yes, keep removing from the stacks until 1. then remove from the list
        {
            CheeseInventorySlot slot = cheeseInventory[i];

            if (slot.finalResultCheeseRuntime.finalResultCheese == cheese.finalResultCheese
            && slot.finalResultCheeseRuntime.quality == cheese.quality)
            {
                if (slot.quantity > remaining)
                {
                    slot.quantity -= remaining;
                    break;
                }
                else
                {
                    remaining -= slot.quantity;
                    cheeseInventory.RemoveAt(i);
                }
            }

            if (remaining <= 0)
                break;
        }

        RefreshCheeseUI();
        OnInventoryChange?.Invoke(null, cheese.finalResultCheese); // soph added

    }
    public void ApplyCheesePenalty()
    {
        bool removedUpper = RemoveOneCheeseOfType(CheeseType.Upper);
        bool removedDowner = RemoveOneCheeseOfType(CheeseType.Downer);

        // Only refresh UI and invoke events if something was removed.
        if (removedUpper || removedDowner)
        {
            RefreshCheeseUI();

            if (removedUpper)
                OnInventoryChange?.Invoke(null, null);

            if (removedDowner)
                OnInventoryChange?.Invoke(null, null);
        }
    }

    private bool RemoveOneCheeseOfType(CheeseType type)
    {
        // Search backwards through inventory slots.
        for (int i = cheeseInventory.Count - 1; i >= 0; i--)
        {
            CheeseInventorySlot slot = cheeseInventory[i];

            if (slot == null ||
                slot.finalResultCheeseRuntime == null ||
                slot.finalResultCheeseRuntime.finalResultCheese == null)
            {
                continue;
            }

            // Check whether this slot contains the requested cheese type.
            if (slot.finalResultCheeseRuntime.finalResultCheese.cheeseType != type)
                continue;

            // Remove exactly one cheese from this stack.
            slot.quantity--;

            // Remove the slot if its quantity reaches zero.
            if (slot.quantity <= 0)
            {
                cheeseInventory.RemoveAt(i);
            }

            return true;
        }

        // No cheese of this type was found.
        return false;
    }
    public bool RemoveCheeseFromSlot(CheeseInventorySlot slot, int amount)
    {
        if (slot == null || amount <= 0)
            return false;

        // Make sure this exact slot still exists in the inventory.
        if (!cheeseInventory.Contains(slot))
            return false;

        if (slot.quantity < amount)
            return false;

        slot.quantity -= amount;

        if (slot.quantity <= 0)
            cheeseInventory.Remove(slot);

        RefreshCheeseUI();

        OnInventoryChange?.Invoke(null, slot.finalResultCheeseRuntime.finalResultCheese);

        return true;
    }

    private void RefreshIngredientUI()
    {
        UIinventory.Refresh(ingredientInventory);
    }
    private void RefreshCheeseUI()
    {
        UIcheeseInventory.RefreshCheeseUIInventory(cheeseInventory);
    }

    public void LoadData(GameData data)
    {
        ingredientInventory.Clear();
        cheeseInventory.Clear();

        currencyInInventory = data.currencyInInventory;
        //load ingredients
        foreach (IngredientSaveData savedItem in data.playerIngredients)
        {
            CheeseIngredientData ingredient =
                ingredientDatabase.GetIngredientByID(savedItem.itemID);

            if (ingredient == null)
            {
                Debug.LogWarning("Could not find ingredient: " + savedItem.itemID);
                continue;
            }

            InventorySlot newSlot = new InventorySlot(ingredient,savedItem.quantity);

            ingredientInventory.Add(newSlot);
        }
        //load cheese
        foreach (CheeseSaveData savedItem in data.playerCheese)
        {
            // Retrieve the shared ScriptableObject definition
            FinalResultCheese cheeseData = cheeseDatabase.GetCheeseByID(savedItem.itemID);

            if (cheeseData == null)
            {
                Debug.LogWarning("Could not find cheese: " + savedItem.itemID);
                continue;
            }
            FinalResultCheese_Runtime runtimeCheese = new FinalResultCheese_Runtime(cheeseData, savedItem.quality);

            CheeseInventorySlot newSlot = new CheeseInventorySlot(runtimeCheese, savedItem.quantity);

            cheeseInventory.Add(newSlot);
        }

        RefreshIngredientUI();
        RefreshCheeseUI();

        OnCurrencyChange?.Invoke();
    }
    public void SaveData(ref GameData data)
    {
        //save ingredients
        data.playerIngredients.Clear();

        foreach (InventorySlot slot in ingredientInventory)
        {
            if (slot.itemData == null)
                continue;
            //save id and quantity into IngredientSaveData - ScriptableObject
            //this converts the data from the inventory slot into a format
            //that can be saved in the GameData class
            IngredientSaveData savedItem = new IngredientSaveData(
                slot.itemData.itemID,
                slot.quantity
            );

            data.playerIngredients.Add(savedItem);
        }

        //save cheese
        data.playerCheese.Clear();

        foreach (CheeseInventorySlot slot in cheeseInventory)
        {
            FinalResultCheese_Runtime runtimeCheese = slot.finalResultCheeseRuntime;
            if (runtimeCheese == null || runtimeCheese.finalResultCheese == null)
                continue;

            CheeseSaveData savedItem = new CheeseSaveData(
                runtimeCheese.finalResultCheese.itemID,
                slot.quantity,
                runtimeCheese.quality
            );

            data.playerCheese.Add(savedItem);
        }
        data.currencyInInventory = currencyInInventory;
    }
}