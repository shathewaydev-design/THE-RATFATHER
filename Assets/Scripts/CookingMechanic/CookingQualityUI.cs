using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CookingQualityUI : MonoBehaviour
{
    //this script handles the Total QUality UI that show up when the player is in last minigame (addAddictve)
    //TODO: show popup text
    //update current total quality
    //TODO: add marker at medium and high quality threshold
    [SerializeField] private TMP_Text totalQualityText;
    [SerializeField] private Image totalQualityProgressBar;
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private GameObject totalQualityPanel;

    private void Start()
    {
        if(totalQualityPanel != null)
        {
            totalQualityPanel.SetActive(false);
        }
    }
    public void UpdateQuality(float totalQuality, float addedQuality)
    {
        if(totalQualityProgressBar != null)
        {
            totalQualityProgressBar.fillAmount = totalQuality / 100;
        }
        ShowQualityPopup(addedQuality);
    }

    public void ShowQualityPopup(float amount)
    {
        if(popupText != null)
        {
            popupText.text = $"+{amount:0} Quality!";

            PopUpAnimation();
        }
    }
    private void PopUpAnimation()
    {
        // Play popup animation here.
    }
    public void TurnOnTotalQualityPanel()
    {
        if(totalQualityPanel != null)
        {
            totalQualityPanel.SetActive(true);
        }
    }
    public void TurnOffTotalQualityPanel()
    {
        if(totalQualityPanel != null)
        {
            totalQualityPanel.SetActive(false);
        }
    }
}