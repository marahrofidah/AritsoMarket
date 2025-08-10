using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public UIDocument uiDocument;
    public AudioSource musicSource;
    private Button musicButton;
    private bool isMusicOn = true;

    // Tambahkan referensi ke Sprite/Texture2D ikon
    public Texture2D iconSoundOn;
    public Texture2D iconSoundOff;

    private VisualElement root;
    private VisualElement popupInfo;
    private VisualElement popupImg;
    private Button infoButton;

    void Start()
    {
        var root = uiDocument.rootVisualElement;

        var playButton = root.Q<Button>("playButton");
        playButton.clicked += () =>
        {
            SceneManager.LoadScene("story");
        };

        musicButton = root.Q<Button>("sound-on");
        UpdateMusicIcon();

        musicButton.clicked += () =>
        {
            isMusicOn = !isMusicOn;
            musicSource.mute = !isMusicOn;
            UpdateMusicIcon();
        };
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

    void OnEnable()
{
    root = uiDocument.rootVisualElement;
    
    popupInfo = root.Q<VisualElement>("popup-info");
    popupImg = root.Q<VisualElement>("popup-img");
    infoButton = root.Q<Button>("info");

    // Load texture dari Resources
   Texture2D texture = Resources.Load<Texture2D>("Sprites/info-aritso");

    // Buat Image baru dan pasang texture-nya
    var imageElement = new Image();
    imageElement.image = texture;

    // (Opsional) Atur ukuran gambar
    imageElement.style.width = 300;
    imageElement.style.height = 200;

    // Tambahkan ke dalam popupImg
    popupImg.Add(imageElement);

    // Toggle popup saat tombol info ditekan
    infoButton.clicked += () =>
    {
        bool isShown = popupInfo.style.display == DisplayStyle.Flex;
        popupInfo.style.display = isShown ? DisplayStyle.None : DisplayStyle.Flex;
    };
}

}
