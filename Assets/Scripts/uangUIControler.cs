using UnityEngine;
using TMPro;

public class UangUIController : MonoBehaviour
{
    public TMP_Text uangText;

    void Start()
    {
        UpdateUangUI();
    }

    void Update()
    {
        UpdateUangUI(); // Bisa dibuat lebih efisien pakai event
    }

    void UpdateUangUI()
    {
        if (uangText != null)
        {
            uangText.text = "Rp. " + GameManager.instance.uangPlayer.ToString("N0");
        }
    }
}