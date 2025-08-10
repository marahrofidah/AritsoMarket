using UnityEngine;
using UnityEngine.SceneManagement;

public class AturHargaButton : MonoBehaviour
{
    public Sprite gambarBarang;  // drag gambar barang di Inspector
    public int hargaHET;         // masukkan harga HET
    public int harga;            // harga awal (bisa diedit nanti di AturHarga)
    public string namaBarang;

    public void PindahKeAturHarga()
    {
        ItemData data = new ItemData
        {
            gambarBarang = gambarBarang,
            hargaHET = hargaHET,
            harga = harga, // tambahkan ini
            namaBarang = namaBarang
        };

        ItemDataManager.Instance.SetItem(data);
        SceneManager.LoadScene("AturHarga"); // nama scene tujuan
    }
}
