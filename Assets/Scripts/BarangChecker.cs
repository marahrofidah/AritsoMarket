using UnityEngine;

public class BarangChecker : MonoBehaviour
{
    public PembeliManager pembeliManager;

    // Fungsi ini bisa kamu panggil ketika tombol "beri barang" ditekan
    public void BeriBarang()
    {
        pembeliManager.TambahBarang();

        // Cek apakah barang yang diberikan sudah sesuai jumlah permintaan
        if (pembeliManager.IsBarangCukup())
        {
            Debug.Log("Barang cukup, pembeli akan pergi.");
            pembeliManager.ProsesKepulanganPembeli();
        }
    }
}
