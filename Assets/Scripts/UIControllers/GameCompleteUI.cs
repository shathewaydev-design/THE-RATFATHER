
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameCompleteUI : MonoBehaviour
{
    

    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI gameCompleteText;
    [SerializeField] private GameObject gameCompletePanel;


    private void Start()
    {
        SubscribeToEvents();
    }

    // private void OnEnable()
    // {

    // }

    private void SubscribeToEvents()
    {
        // if(DayManager.Instance != null)
        // {
        //     DayManager.Instance.OnWeekEnd += UpdateGameOverUI;
        // }
        if(SlumsLevelManager.Instance != null)
        {
            SlumsLevelManager.Instance.GameOver1 += UpdateGameOver1UI;
            SlumsLevelManager.Instance.GameEnding1 += UpdateGameEnding1UI;
        }
        
    }


    private void UpdateGameOver1UI()
    {
        gameCompletePanel.gameObject.SetActive(true);
        gameCompleteText.text = "You was not able to pay off your debt to the Mafia. They came to kill you. Is this how you wanted for it to end? ";
        
    }

    private void UpdateGameEnding1UI()
    {
        gameCompletePanel.gameObject.SetActive(true);
        gameCompleteText.text = "You were able to pay off your debt to the Mafia. 50,000 chedz? Never thought you would make it this far. You are safe for now.";
        
    }

    private void OnDisable()
    {
        // if(DayManager.Instance != null)
        // {
        //     DayManager.Instance.OnWeekEnd -= UpdateGameOverUI;
        // }
        if(SlumsLevelManager.Instance != null)
        {
            SlumsLevelManager.Instance.GameOver1 -= UpdateGameOver1UI;
            SlumsLevelManager.Instance.GameEnding1 -= UpdateGameEnding1UI;
        }
       
    }
}
