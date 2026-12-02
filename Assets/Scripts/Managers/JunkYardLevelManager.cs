using UnityEngine;
using Yarn.Unity;

public class JunkYardLevelManager : MonoBehaviour
{
    // EVENTS ------------------------------------------------------->>>

    // VARIABLES ----------------------------------------------------->>>
    public ComicCutsceneData renattoSeesAnOldFriend; // FOR WHEN SOLDATO IS DEFEATED!!!

    public GameObject dialoguePanel; // to set off at begining of level

    // METHODS ----------------------------------------------------->>>

    public void OnSoldatoDefeat()
    {

        ComicCutsceneManager.Instance.SetToPlayCutscene(renattoSeesAnOldFriend);
    }



    // Unity Methods --->>>


    void Start()
    {
        
        if (dialoguePanel.activeSelf)
        {
            dialoguePanel.SetActive(false);
        }

    }

    void Update()
    {
        
    }

    private void OnEnable()
    {
        SoldatoScript.bossDeath += OnSoldatoDefeat;
    }

    private void OnDisable()
    {
        SoldatoScript.bossDeath -= OnSoldatoDefeat;
    }

}
