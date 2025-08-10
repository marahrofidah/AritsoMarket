using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public enum JenisBarang
{
    BukuCatatan,
    BukuGrid,
    BukuGambar,
    PensilKayu,
    PensilMekanik,
    Bolpoin,
    Gunting,
    Crayon,
    SpidolWarna,
    Penghapus,
    Rautan,
    Penggaris
    
}

public class ProdukPabrik : MonoBehaviour
{
    public int hargaProduk; // harga dalam angka, misal 126000
    public TextMeshProUGUI teksUang; // teks untuk tampilkan uang pemain
    public Button tombolBuy;
    public JenisBarang jenisBarang;


    void Start()
    {
        tombolBuy.onClick.AddListener(BeliProduk);
        UpdateUI();
    }

    void BeliProduk()
{
    if (GameManager.instance.uangPlayer >= hargaProduk)
    {
        GameManager.instance.uangPlayer -= hargaProduk;

        switch (jenisBarang)
        {
            case JenisBarang.BukuCatatan:
                GameManager.instance.jumlahBukuCatatan += 12;
                break;
            case JenisBarang.BukuGrid:
                GameManager.instance.jumlahBukuGrid += 12;
                break;
            case JenisBarang.BukuGambar:
                GameManager.instance.jumlahBukuGambar += 12;
                break;
            case JenisBarang.PensilKayu:
                GameManager.instance.jumlahPensilKayu += 12;
                break;
            case JenisBarang.PensilMekanik:
                GameManager.instance.jumlahPensilMekanik += 12;
                break;
            case JenisBarang.Bolpoin:
                GameManager.instance.jumlahBolpoin += 12;
                break;
            case JenisBarang.Gunting:
                GameManager.instance.jumlahGunting += 12;
                break;
            case JenisBarang.Crayon:
                GameManager.instance.jumlahCrayon += 12;
                break;
            case JenisBarang.SpidolWarna:
                GameManager.instance.jumlahSpidolWarna += 12;
                break;
            case JenisBarang.Penghapus:
                GameManager.instance.jumlahPenghapus += 12;
                break;
            case JenisBarang.Rautan:
                GameManager.instance.jumlahRautan += 12;
                break;
            case JenisBarang.Penggaris:
                GameManager.instance.jumlahPenggaris += 12;
                break;
        }

        Debug.Log("Berhasil beli " + jenisBarang + ". Jumlah sekarang: " + GetJumlahBarang(jenisBarang));
    }
    else
    {
        Debug.Log("Uang tidak cukup!");
    }

    UpdateUI();
}

int GetJumlahBarang(JenisBarang jenis)
{
    switch (jenis)
    {
        case JenisBarang.BukuCatatan:
            return GameManager.instance.jumlahBukuCatatan;
        case JenisBarang.BukuGrid:
            return GameManager.instance.jumlahBukuGrid;
        case JenisBarang.BukuGambar:
            return GameManager.instance.jumlahBukuGambar;
        case JenisBarang.PensilKayu:
            return GameManager.instance.jumlahPensilKayu;
        case JenisBarang.PensilMekanik:
            return GameManager.instance.jumlahPensilMekanik;
        case JenisBarang.Bolpoin:
            return GameManager.instance.jumlahBolpoin;
        case JenisBarang.Gunting:
            return GameManager.instance.jumlahGunting;
        case JenisBarang.Crayon:
            return GameManager.instance.jumlahCrayon;
        case JenisBarang.SpidolWarna:
            return GameManager.instance.jumlahSpidolWarna;
        case JenisBarang.Penghapus:
            return GameManager.instance.jumlahPenghapus;
        case JenisBarang.Rautan:
            return GameManager.instance.jumlahRautan;
        case JenisBarang.Penggaris:
            return GameManager.instance.jumlahPenggaris;
        default:
            return 0;
    }
}

    void UpdateUI()
    {
        teksUang.text = "Rp" + GameManager.instance.uangPlayer.ToString("N0"); // Format pakai ribuan
    }
}
