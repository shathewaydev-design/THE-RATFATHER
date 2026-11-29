using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using StarterAssets;

public class AddAddictive : MonoBehaviour
{
    private ThirdPersonController thirdPersonController;
    
    public RectTransform arrow;
    public RectTransform greenZone;
    public RectTransform orangeZone;

    private float defaultSpeed;
    private int successfulHits;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float incrementalSpeed = 20f;
    private float direction = 1f;

    [SerializeField] private float leftBound;
    [SerializeField] private float rightBound;

    void Start()
    {
        thirdPersonController = ThirdPersonController.Instance;
        defaultSpeed = speed;

        RandomizeOrangeZone();
    }
    void OnEnable()
    {
        //speed = defaultSpeed;
        successfulHits = 0;
    }

    void Update()
    {
        MoveArrow();

        if (thirdPersonController.sprinkle.WasPressedThisFrame())
        {
            HandleHit();
        }
    }

    void MoveArrow()
    {
        arrow.anchoredPosition += Vector2.right * speed * direction * Time.deltaTime;

        if (arrow.anchoredPosition.x >= rightBound)
        {
            direction = -1f;
        }
        else if (arrow.anchoredPosition.x <= leftBound)
        {
            direction = 1f;
        }
    }

    void HandleHit()
    {
        SoundManager.Instance.PlayUISound(SoundManager.Instance.sprinkleAddictive);

        float arrowX = arrow.anchoredPosition.x;
        successfulHits++;

        speed = speed * (100+incrementalSpeed) / 100; // Increase speed after each hit
        
            
        if (IsInside(arrow, greenZone))
        {
            //RandomizeOrangeZone();
            CookingManager.Instance.AddMinigameQuality(3f);
            
        }
        else if (IsInside(arrow, orangeZone))
        {
            CookingManager.Instance.AddMinigameQuality(2f);
        }
        else
        {
            CookingManager.Instance.AddMinigameQuality(-2f);
        }

        // Clamp quality
        ShowSprinkleFeedback();
        RandomizeOrangeZone();

        if (successfulHits >= 4)
        {
            FinishMinigame();
            SoundManager.Instance.PlayUISound(SoundManager.Instance.cookingComplete);
        }
    }

    bool IsInside(RectTransform a, RectTransform b)
    {
        float aX = a.anchoredPosition.x;
        float bMin = b.anchoredPosition.x - b.rect.width / 2;
        float bMax = b.anchoredPosition.x + b.rect.width / 2;

        return aX >= bMin && aX <= bMax;
    }

    void RandomizeOrangeZone()
    {
        float randomX = Random.Range(leftBound + 50f, rightBound - 50f);
        orangeZone.anchoredPosition = new Vector2(randomX, orangeZone.anchoredPosition.y);
    }

    void FinishMinigame()
    {


        //CheeseData cheese = new CheeseData(session.stability);
        //reset values
        successfulHits = 0;
        speed = defaultSpeed;

        // Send to inventory or manager
        //Debug.Log("Final Stability: " + cheese.finalQuality);
        
        // TODO: InventorySystem.Add(cheese);
        CookingManager.Instance.FinishCooking();
    }

    void ShowSprinkleFeedback()
    {
        // Hook animation / VFX here
        Debug.Log("Sprinkling sugar...");
    }
}