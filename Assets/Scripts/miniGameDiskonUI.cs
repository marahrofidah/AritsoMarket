using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class MiniGameDiskonUI : MonoBehaviour
{
    public TMP_Text teksDiskonPersen1;
    public TMP_Text teksDiskonPersen2;
    public TMP_Text teksHargaAsli1;
    public TMP_Text teksHargaAsli2;
    public TMP_Text teksPotongan1;
    public TMP_Text teksPotongan2;
    // public TMP_Text teksHargaDiskon;

    public TMP_Text pilihanHarga1;
    public TMP_Text pilihanHarga2;
    public TMP_Text pilihanHarga3;
    public GameObject popupBenar;
    public GameObject popupSalah;

    private int jawabanBenar;
    private int hargaDiskonFinal;
    private string namaBarang;
    void Start()
    {
        var data = ItemDataManager.Instance?.dataTerpilih;

        if (data == null)
        {
            Debug.LogError("Data barang tidak tersedia di MiniGame");
            return;
        }

        int hargaAsli = data.hargaHET;
        int persenDiskon = data.persenDiskon;
        int potongan = hargaAsli * persenDiskon / 100;
        int hargaAkhir = hargaAsli - potongan;

        // Tampilkan informasi diskon
        teksDiskonPersen1.text = persenDiskon + "%";
        teksDiskonPersen2.text = persenDiskon + "%";
        teksHargaAsli1.text = hargaAsli.ToString("N0");
        teksHargaAsli2.text = hargaAsli.ToString("N0");
        teksPotongan1.text = potongan.ToString("N0");
        teksPotongan2.text = potongan.ToString("N0");
        // teksHargaDiskon.text = hargaAkhir.ToString("N0");

        // Buat 2 jawaban salah
        int salah1 = hargaAkhir + Random.Range(1000, 3000);
        int salah2 = hargaAkhir - Random.Range(1000, 3000);
        if (salah2 < 0) salah2 = hargaAkhir + Random.Range(2000, 4000); // biar gak minus

        // Masukkan ke list lalu acak
        List<int> pilihan = new List<int> { hargaAkhir, salah1, salah2 };
        Shuffle(pilihan);

        // Tampilkan ke UI
        pilihanHarga1.text = pilihan[0].ToString("N0");
        pilihanHarga2.text = pilihan[1].ToString("N0");
        pilihanHarga3.text = pilihan[2].ToString("N0");

        jawabanBenar = hargaAkhir;
        hargaDiskonFinal = hargaAkhir;
        namaBarang = data.namaBarang;
    }

    // Fungsi acak list
    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }

    public void CekJawaban(int userInput)
    {
        if (userInput == jawabanBenar)
        {
            popupBenar.SetActive(true);

            // Ambil data barang dan hitung harga diskon
            var data = ItemDataManager.Instance?.dataTerpilih;
            if (data != null)
            {
                int hargaAsli = data.hargaHET;
                int persenDiskon = data.persenDiskon;
                int hargaDiskonFinal = hargaAsli - (hargaAsli * persenDiskon / 100);

                // Simpan ke PlayerPrefs
                PlayerPrefs.SetInt("harga_" + data.namaBarang, hargaDiskonFinal);
                PlayerPrefs.Save();

                // Update juga ke HargaBarangManager
                HargaBarangManager.Instance.SetHarga(data.namaBarang, hargaDiskonFinal);
            }
        }
        else
        {
            popupSalah.SetActive(true);
        }
    }

    public void OnBackPressed()
    {
        SceneManager.LoadScene("Diskon"); // Ganti dengan nama scene kamu
    }
    
    public void PindahKeToko()
    {
    SceneManager.LoadScene("Toko"); 
    }

}
