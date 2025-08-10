using System.Collections; 
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;


public class StoryUIManager : MonoBehaviour
{
    public UIDocument uiDocument;
    public AudioSource musicSource;
    public Texture2D iconSoundOn;
    public Texture2D iconSoundOff;

    private Label storyText;
    private Button nextButton;
    private Button musicButton;
    private Button quitButton;

    private bool isMusicOn = true;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    private string[] stories = new string[]
    {
        "29 Februari. Kedua orang tuaku meninggal karena kecelakaan.",
        "Saat itu, aku sungguh sedih. Tapi, aku sadar masalahnya tidak selesai sampai situ saja",
        "Aku harus mengurus segala biaya hidup sendirian. Aku merasa benar-benar sendiri.",
        "Tapi mau bagaimana lagi? Aku memutuskan untuk melanjutkan bisnis kecil toko ATK milik keluargaku.",
        "Aku harus berpikir agar bagaimana toko ini bisa terus mendapatkan untung! Demi menyambung hidup!"
    };

    private int storyIndex = 0;

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        storyText = root.Q<Label>("storyText");
        nextButton = root.Q<Button>("next");
        musicButton = root.Q<Button>("sound-on");
        quitButton = root.Q<Button>("quit");

        nextButton.clicked += OnNextClicked;
        musicButton.clicked += OnMusicToggle;
        quitButton.clicked += () =>
        {
            Application.Quit();
            Debug.Log("Game Closed");
        };

        UpdateMusicIcon();
        StartTyping(stories[storyIndex]);
    }

    void OnNextClicked()    
    {
        if (isTyping)
    {
        StopCoroutine(typingCoroutine);
        storyText.text = stories[storyIndex];
        isTyping = false;
        return;
    }

    storyIndex++;
    if (storyIndex < stories.Length)
    {
        StartTyping(stories[storyIndex]);
    }
    else
    {
        
        SceneManager.LoadScene("tutorial");
    }
    }


    void StartTyping(string fullText)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText(fullText));
    }

    IEnumerator TypeText(string fullText)
    {
        storyText.text = "";
        isTyping = true;

        foreach (char c in fullText)
        {
            storyText.text += c;
            yield return new WaitForSeconds(0.04f);
        }

        isTyping = false;
    }

    void OnMusicToggle()
    {
        isMusicOn = !isMusicOn;
        musicSource.mute = !isMusicOn;
        UpdateMusicIcon();
    }

    void UpdateMusicIcon()
    {
        musicButton.text = "";
        if (isMusicOn && iconSoundOn != null)
            musicButton.style.backgroundImage = new StyleBackground(iconSoundOn);
        else if (!isMusicOn && iconSoundOff != null)
            musicButton.style.backgroundImage = new StyleBackground(iconSoundOff);
        else
            musicButton.style.backgroundImage = null;
    }
}
