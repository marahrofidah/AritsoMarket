using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class tutorial : MonoBehaviour
{
    public Sprite[] tutorialImages;
    public Image tutorialImageUI;
    public GameObject tutorialPanel;

    public Image fadeImage; 
    public float fadeDuration = 1f;

    private int currentIndex = 0;

    void Start()
    {
        currentIndex = 0;
        ShowImage(currentIndex);
        fadeImage.gameObject.SetActive(false); 
    }

    public void NextImage()
    {
        currentIndex++;

        if (currentIndex < tutorialImages.Length)
        {
            ShowImage(currentIndex);
        }
        else
        {
            StartCoroutine(TransitionToScene("Toko"));
        }
    }

    void ShowImage(int index)
    {
        if (index >= 0 && index < tutorialImages.Length)
        {
            tutorialImageUI.sprite = tutorialImages[index];
        }
    }

    IEnumerator TransitionToScene(string sceneName)
    {
        fadeImage.gameObject.SetActive(true);
        Color c = fadeImage.color;

        // Fade to black
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            float alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            fadeImage.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }

        fadeImage.color = new Color(c.r, c.g, c.b, 1); // Pastikan full hitam
        SceneManager.LoadScene(sceneName);
    }
}
