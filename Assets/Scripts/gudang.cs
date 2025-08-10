using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class gudang : MonoBehaviour
{
    
    public GameObject panelBuku;
    public GameObject panelAlatTulis;
    public GameObject panelAlatKreasi;
    public GameObject panelLainnya;

    public void KtgoriBuku()
    {
        panelBuku.SetActive(true);
        panelAlatTulis.SetActive(false);
        panelAlatKreasi.SetActive(false);
        panelLainnya.SetActive(false);
    }

    public void KtgoriAlatTulis()
    {
        panelBuku.SetActive(false);
        panelAlatTulis.SetActive(true);
        panelAlatKreasi.SetActive(false);
        panelLainnya.SetActive(false);
    }

    public void KtgoriAlatKreasi()
    {
        panelBuku.SetActive(false);
        panelAlatTulis.SetActive(false);
        panelAlatKreasi.SetActive(true);
        panelLainnya.SetActive(false);
    }

    public void KtgoriLainnya()
    {
        panelBuku.SetActive(false);
        panelAlatTulis.SetActive(false);
        panelAlatKreasi.SetActive(false);
        panelLainnya.SetActive(true);
    }

    public void BalikKeToko()
    {
        SceneManager.LoadScene("toko");
    }

    public TextMeshProUGUI teksJumlahBukuCatatan;
    public TextMeshProUGUI teksJumlahBukuGrid;
    public TextMeshProUGUI teksJumlahBukuGambar;
    public TextMeshProUGUI teksJumlahPensilKayu;
    public TextMeshProUGUI teksJumlahPensilMekanik;
    public TextMeshProUGUI teksJumlahBolpoin;
    public TextMeshProUGUI teksJumlahGunting;
    public TextMeshProUGUI teksJumlahCrayon;
    public TextMeshProUGUI teksJumlahSpidolWarna;
    public TextMeshProUGUI teksJumlahPenghapus;
    public TextMeshProUGUI teksJumlahRautan;
    public TextMeshProUGUI teksJumlahPenggaris;
    
    void Start(){
        teksJumlahBukuCatatan.text = GameManager.instance.jumlahBukuCatatan + " pcs";
        teksJumlahBukuGrid.text = GameManager.instance.jumlahBukuGrid + " pcs";
        teksJumlahBukuGambar.text = GameManager.instance.jumlahBukuGambar + " pcs";
        teksJumlahPensilKayu.text = GameManager.instance.jumlahPensilKayu + " pcs";
        teksJumlahPensilMekanik.text = GameManager.instance.jumlahPensilMekanik + " pcs";
        teksJumlahBolpoin.text = GameManager.instance.jumlahBolpoin + " pcs";
        teksJumlahGunting.text = GameManager.instance.jumlahGunting + " pcs";
        teksJumlahCrayon.text = GameManager.instance.jumlahCrayon + " pack";
        teksJumlahSpidolWarna.text = GameManager.instance.jumlahSpidolWarna + " pack";
        teksJumlahPenghapus.text = GameManager.instance.jumlahPenghapus + " pcs";
        teksJumlahRautan.text = GameManager.instance.jumlahRautan + " pcs";
        teksJumlahPenggaris.text = GameManager.instance.jumlahPenggaris + " pcs";
        
    }

}
