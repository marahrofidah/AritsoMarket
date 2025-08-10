using UnityEngine;
using UnityEngine.EventSystems;

public class DropArea : MonoBehaviour, IDropHandler
{
    public PembeliManager pembeliManager;
    public void OnDrop(PointerEventData eventData)
    {
        DragItem item = eventData.pointerDrag.GetComponent<DragItem>();
        if (item != null)
        {
            // Tambahkan uang sesuai harga barang
            GameManager.instance.TambahUang(item.hargaBarang);

            // Kurangi stok dan hilangkan item
            item.KurangiStok();
            if (pembeliManager != null)
            {
                pembeliManager.TambahBarang();
            }


            Debug.Log("Item " + item.namaBarang + " dikirim ke pembeli. Tambah uang: " + item.hargaBarang);
        }
    }
}
