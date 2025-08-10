using UnityEngine;

public class ItemDataManager : MonoBehaviour
{
    public static ItemDataManager Instance;

    public ItemData dataTerpilih;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // agar tidak terhapus saat pindah scene
        }
        else
        {
            Destroy(gameObject);
        }
    }

     public void SetItem(ItemData item)
    {
        dataTerpilih = item;
        Debug.Log("ItemData diset. Nama: " + item.namaBarang); // Debug tambahan
    }
}
