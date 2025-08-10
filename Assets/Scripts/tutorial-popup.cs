using UnityEngine;
using UnityEngine.UI;

public class TutorialPopup : MonoBehaviour
{
    public GameObject tutorialPanel; // Drag TutorialPanel ke sini di inspector

    void Start()
    {
        // Awal game, panel tutorial aktif
        tutorialPanel.SetActive(true);
    }

    public void TutupTutorial()
    {
        // Saat tombol lanjut ditekan
        tutorialPanel.SetActive(false);
    }
}

