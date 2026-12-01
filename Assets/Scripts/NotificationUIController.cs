using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class NotificationUIController : MonoBehaviour
{
    public static NotificationUIController Instance;

    [SerializeField]
    private RectTransform panel;

    //[SerializeField] private Text messageText;
    [SerializeField] private TextMeshProUGUI messageText;
    

    private Vector2 hiddenPos;
    private Vector2 shownPos;
    private Animator notificationController;

    private void Awake()
    {
        Instance = this;

        hiddenPos = new Vector2(600, 0);
        shownPos = new Vector2(0, 0);

        //panel.anchoredPosition = hiddenPos;
    }
    private void OnEnable()
    {
        if(RequestManager.Instance != null)
        {
            RequestManager.Instance.OnRequestCreated += ShowRequestNotification;    
        }
        
    }

    private void OnDisable()
    {
        if (RequestManager.Instance != null)
        {
            RequestManager.Instance.OnRequestCreated -= ShowRequestNotification;
        }
    }


    void Start()
    {
        notificationController = GetComponent<Animator>();
        
    }
    private void ShowRequestNotification(RequestData request)
    {
        ShowNotification("A new request has been created");
    }
    public void ShowNotification(string message)
    {
        StopAllCoroutines();

        StartCoroutine(
            AnimateNotification(message)
        );
    }

    private IEnumerator AnimateNotification(
        string message)
    {
        messageText.text = message;
        SoundManager.Instance.PlayUISound(SoundManager.Instance.notificationSound);
        // panel.anchoredPosition = shownPos;

        // yield return new WaitForSeconds(2f);

        // panel.anchoredPosition = hiddenPos;
        notificationController.SetTrigger("appear");
        yield return new WaitForSeconds(0.1f);
    }
}