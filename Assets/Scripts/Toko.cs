using UnityEngine;
using UnityEngine.UI;
using TMPro; // Untuk TextMeshPro
using UnityEngine.SceneManagement;

public class Toko : MonoBehaviour
{
   
    public Button musicToggleButton;
    public Image musicIconImage; // u/ ikon music
    public Sprite iconSoundOn;
    public Sprite iconSoundOff;

    public Button exitButton;
    public AudioSource musicSource;

    private bool isMusicOn = true;
    public GameObject pabrikButton;
    public GameObject gudangButton;
    public GameObject uangUI;
    public GameObject hariUI;
    public GameObject pointBahagiaUI;

    public TextMeshProUGUI uangText; // ui u/tmbhkn uang
    private int uangPemain = 100000;  // Rp. 50.000

    void Start()
    {
        // ShowImage(currentIndex);

        musicToggleButton.onClick.AddListener(OnMusicToggle);
        exitButton.onClick.AddListener(OnExitClicked);

        UpdateMusicIcon();
        UpdateUangUI(); // uang awl
    }

    

    void OnMusicToggle()
    {
        isMusicOn = !isMusicOn;
        musicSource.mute = !isMusicOn;
        UpdateMusicIcon();
    }

    void UpdateMusicIcon()
    {
        if (isMusicOn && iconSoundOn != null)
            musicIconImage.sprite = iconSoundOn;
        else if (!isMusicOn && iconSoundOff != null)
            musicIconImage.sprite = iconSoundOff;
    }

    void OnExitClicked()
    {
        //tutorialPanel.SetActive(false);
        Debug.Log("Game Closed");
        Application.Quit();
    }



    void UpdateUangUI()
{
    if (uangText != null)
        uangText.text = "Rp. " + GameManager.instance.uangPlayer.ToString("N0");
}


    public void TambahUang(int jumlah)
    {
        uangPemain += jumlah;
        UpdateUangUI();
    }

    public void PindahKePabrik()
    {
        SceneManager.LoadScene("pabrik");
    }
    
    public void PindahKeGudang()
    {
    SceneManager.LoadScene("gudang"); 
    }

}
