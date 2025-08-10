using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    public TMP_Text timeText;
    public float startTime = 30f;

    private float currentTime;
    private bool isCounting = true;

    void Start()
    {
        currentTime = startTime;
        UpdateTimeDisplay();
    }

    void Update()
    {
        if (!isCounting) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            isCounting = false;
            OnTimeOut();
        }

        UpdateTimeDisplay();
    }

    void UpdateTimeDisplay()
    {
        timeText.text = Mathf.CeilToInt(currentTime) + "s";
    }

    void OnTimeOut()
    {
        Debug.Log("Waktu habis!");
        // Tambahkan logika kalau waktu habis, misalnya gagal atau auto next
    }
}
