using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string namaBarang;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector3 startPosition;
    public int hargaBarang = 0;
    private bool sudahDibeli = false;
    public SpawnerBarang spawnerAsal; // biar bisa panggil kembali spawnernya
    public int stok;




    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
{
    startPosition = rectTransform.anchoredPosition;
    hargaBarang = HargaBarangManager.Instance.GetHarga(namaBarang);
    Debug.Log($"Harga barang {namaBarang} diupdate jadi: {hargaBarang}");
    CheckStock();
}


    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!AdaStok()) return;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!AdaStok()) return;
        rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        // Kalau belum dibeli, kembalikan posisi
        if (!sudahDibeli)
        {
            rectTransform.anchoredPosition = startPosition;
        }
    }

  void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("pembeli"))
    {
        GameManager.instance.TambahUang(hargaBarang);
        KurangiStok();

        // Tambahan komunikasi ke PembeliManager
        PembeliManager pm = FindObjectOfType<PembeliManager>();
        if (pm != null)
        {
            pm.TambahBarang();

        }

        Destroy(gameObject);
    }
}

public void ResetPosisi()
{
    transform.localPosition = startPosition;
    canvasGroup.blocksRaycasts = true;
}

    public void KurangiStok()
    {
        GameManager gm = GameManager.instance;

        switch (namaBarang)
        {
            case "BukuCatatan":
                gm.jumlahBukuCatatan--;
                break;
            case "BukuGrid":
                gm.jumlahBukuGrid--;
                break;
            case "BukuGambar":
                gm.jumlahBukuGambar--;
                break;
            case "PensilKayu":
                gm.jumlahPensilKayu--;
                break;
            case "PensilMekanik":
                gm.jumlahPensilMekanik--;
                break;
            case "Bolpoin":
                gm.jumlahBolpoin--;
                break;
            case "Gunting":
                gm.jumlahGunting--;
                break;
            case "Crayon":
                gm.jumlahCrayon--;
                break;
            case "SpidolWarna":
                gm.jumlahSpidolWarna--;
                break;
            case "Penghapus":
                gm.jumlahPenghapus--;
                break;
            case "Rautan":
                gm.jumlahRautan--;
                break;
            case "Penggaris":
                gm.jumlahPenggaris--;
                break;
                // Tambahkan barang lain
        }

        //gm.TambahUang(hargaBarang);
        CheckStock();
        //Destroy(gameObject); // Hapus object
    }

    public void CheckStock()
    {
        if (!AdaStok())
        {
            gameObject.SetActive(false);
        }
    }

    bool AdaStok()
    {
        GameManager gm = GameManager.instance;

        switch (namaBarang)
        {
            case "BukuCatatan": return gm.jumlahBukuCatatan > 0;
            case "BukuGrid": return gm.jumlahBukuGrid > 0;
            case "BukuGambar": return gm.jumlahBukuGambar > 0;
            case "PensilKayu": return gm.jumlahPensilKayu > 0;
            case "PensilMekanik": return gm.jumlahPensilMekanik > 0;
            case "Bolpoin": return gm.jumlahBolpoin > 0;
            case "Gunting": return gm.jumlahGunting > 0;
            case "Crayon": return gm.jumlahCrayon > 0;
            case "SpidolWarna": return gm.jumlahSpidolWarna > 0;
            case "Penghapus": return gm.jumlahPenghapus > 0;
            case "Rautan": return gm.jumlahRautan > 0;
            case "Penggaris": return gm.jumlahPenggaris > 0;
             default: return false;
        }

       
    }
}
