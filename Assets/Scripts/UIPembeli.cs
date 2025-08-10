using UnityEngine;

public class UIPembeli : MonoBehaviour
{
    public string namaBarang;
    public int jumlahDiminta;
    private int jumlahDiterima = 0;

    public Transform swapPoint;

    public void TerimaBarang(string nama)
    {
        if (nama != namaBarang) return;

        jumlahDiterima++;
        Debug.Log("Pembeli menerima: " + jumlahDiterima + "/" + jumlahDiminta);

        if (jumlahDiterima >= jumlahDiminta)
        {
            // Pesanan selesai, kembali ke swap point
            transform.position = swapPoint.position;
            Debug.Log("Pesanan pembeli selesai!");
            // (Bisa tambahkan efek animasi, dll.)
        }
    }
}

