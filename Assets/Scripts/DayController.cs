using UnityEngine;
using UnityEngine.UI;

public class DayController : MonoBehaviour
{
    public int currentDay = 1;
    private float playTime = 0f;
    private bool hasShownPopup = false;

    public Text hariText;
    public GameObject popupPanel;
    public Text popupText;
    public Button nextButton;

    void Start()
    {
        UpdateDayUI();
        popupPanel.SetActive(false);
        nextButton.onClick.AddListener(NextDay);
    }

    void Update()
    {
        playTime += Time.deltaTime;

        if (playTime >= 300f && !hasShownPopup)
        {
            ShowPopup();
            hasShownPopup = true;
        }
    }

    void ShowPopup()
    {
        popupText.text = $"Penghasilan Hari ke-{currentDay}: Rp xxx.xxx";
        popupPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void NextDay()
    {
        currentDay++;
        playTime = 0f;
        hasShownPopup = false;
        popupPanel.SetActive(false);
        Time.timeScale = 1f;
        UpdateDayUI();
    }

    void UpdateDayUI()
    {
        hariText.text = $"Hari ke-{currentDay}";
    }
}

