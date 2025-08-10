using System.Collections.Generic;
using UnityEngine;

public class HargaBarangManager : MonoBehaviour
{
    public static HargaBarangManager Instance;

    private Dictionary<string, int> hargaBarangDict = new Dictionary<string, int>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // Inisialisasi harga default
        hargaBarangDict["BukuCatatan"] = 13000;
        hargaBarangDict["BukuGrid"] = 4000;
        hargaBarangDict["BukuGambar"] = 9000;
        hargaBarangDict["PensilKayu"] = 2000;
        hargaBarangDict["PensilMekanik"] = 4000;
        hargaBarangDict["Bolpoin"] = 3000;
        hargaBarangDict["Gunting"] = 4000;
        hargaBarangDict["Crayon"] = 16000;
        hargaBarangDict["SpidolWarna"] = 9000;
        hargaBarangDict["Penghapus"] = 2000;
        hargaBarangDict["Rautan"] = 2000;
        hargaBarangDict["Penggaris"] = 3000;

        // Periksa apakah ada harga yang disimpan sebelumnya
        List<string> daftarBarang = new List<string>(hargaBarangDict.Keys);
        foreach (var nama in daftarBarang)
        {
            string key = "harga_" + nama;
            if (PlayerPrefs.HasKey(key))
            {
                hargaBarangDict[nama] = PlayerPrefs.GetInt(key);
            }
        }
    }

    public void SetHarga(string namaBarang, int harga)
    {
        hargaBarangDict[namaBarang] = harga;
    }

    public int GetHarga(string namaBarang)
    {
        return hargaBarangDict.ContainsKey(namaBarang) ? hargaBarangDict[namaBarang] : 0;
    }
}
