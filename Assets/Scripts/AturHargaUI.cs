using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class AturHargaUI : MonoBehaviour
{
    public Image gambarBarang;
    public TMP_Text hargaHETText;
    public TMP_Text hargaText;
    public GameObject notifPanel;
    private ItemData data; // ✅ Dideklarasikan di luar Start()
    public RectTransform notifRect; // 🟢 Panel notifikasi sebagai RectTransform
    public Vector2 posisiAwal;
    public Vector2 posisiTujuan;

    void Start()
    {
        data = ItemDataManager.Instance?.dataTerpilih;

        if (data == null)
        {
            Debug.LogError("ItemDataManager atau dataTerpilih null di Start()");
            return;
        }

        gambarBarang.sprite = data.gambarBarang;
        hargaHETText.text = "Rp. " + data.hargaHET.ToString("N0");
        hargaText.text = "Rp. " + data.harga.ToString("N0");

        posisiAwal = new Vector2(-12, 300); // misalnya di atas layar
        posisiTujuan = new Vector2(-12, 170); // posisi normal

        notifRect.anchoredPosition = posisiAwal; // Panel mulai di atas
        notifPanel.SetActive(false);
    }

    public void TambahHarga()
    {
        data.harga += 1000;
        hargaText.text = "Rp. " + data.harga.ToString("N0");
    }

    public void KurangiHarga()
    {
        if (data.harga > 0)
        {
            data.harga -= 1000;
            hargaText.text = "Rp. " + data.harga.ToString("N0");
        }
    }
    public void SimpanHargaBaru()
    {
        var data = ItemDataManager.Instance?.dataTerpilih;

        if (data == null)
        {
            Debug.LogError("Gagal simpan: dataTerpilih null!");
            return;
        }

        HargaBarangManager.Instance.SetHarga(data.namaBarang, data.harga);
        Debug.Log("ItemDataManager.Instance = " + ItemDataManager.Instance);
        Debug.Log("dataTerpilih = " + ItemDataManager.Instance?.dataTerpilih);

        notifPanel.SetActive(true);
        StartCoroutine(SlideNotif());

    }
    System.Collections.IEnumerator SlideNotif()
    {   
    float durasi = 0.5f; // setengah detik animasi
    float waktu = 0f;

    while (waktu < durasi)
    {
        waktu += Time.deltaTime;
        float t = Mathf.Clamp01(waktu / durasi);
        notifRect.anchoredPosition = Vector2.Lerp(posisiAwal, posisiTujuan, t);
        yield return null;
    }

    yield return new WaitForSeconds(2f);

    // Sembunyikan notifikasi lagi
    notifPanel.SetActive(false);
    notifRect.anchoredPosition = posisiAwal; // reset ke atas
    }
public void PindahKeDiskon()
{
    // Pastikan data tidak null
    var data = ItemDataManager.Instance?.dataTerpilih;

    if (data == null)
    {
        Debug.LogError("Gagal pindah: dataTerpilih null!");
        return;
    }

    SceneManager.LoadScene("Diskon"); // Ganti "Diskon" dengan nama scene sebenarnya
}

}
