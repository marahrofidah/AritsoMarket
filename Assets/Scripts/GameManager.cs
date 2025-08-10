using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

     public int uangPlayer;

    private const string KEY_UANG = "uangPlayer";


    // Stok barang
    public int jumlahBukuCatatan = 0;
    public int jumlahBukuGrid = 0;
    public int jumlahBukuGambar = 0;
    public int jumlahPensilKayu = 0;
    public int jumlahPensilMekanik = 0;
    public int jumlahBolpoin = 0;
    public int jumlahGunting = 0;
    public int jumlahCrayon = 0;
    public int jumlahSpidolWarna = 0;
    public int jumlahPenghapus = 0;
    public int jumlahRautan = 0;
    public int jumlahPenggaris = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // // Cek apakah sudah pernah disimpan sebelumnya
            if (PlayerPrefs.HasKey(KEY_UANG))
            {
                uangPlayer = PlayerPrefs.GetInt(KEY_UANG); // Ambil data tersimpan
            }
            else
            {
                uangPlayer = 200000; // Default pertama kali main
                PlayerPrefs.SetInt(KEY_UANG, uangPlayer);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void TambahUang(int jumlah)
{
    uangPlayer += jumlah;
        PlayerPrefs.SetInt(KEY_UANG, uangPlayer); // Simpan
    PlayerPrefs.Save();
}

public void KurangiUang(int jumlah)
{
    uangPlayer -= jumlah;
    PlayerPrefs.SetInt(KEY_UANG, uangPlayer); // Simpan
    PlayerPrefs.Save();
}

    public void SimpanUang()
    {
        PlayerPrefs.SetInt(KEY_UANG, uangPlayer);
        PlayerPrefs.Save();
    }

    public void ResetUangKeDefault()
    {
        uangPlayer = 200000;
        SimpanUang();
    }
}
