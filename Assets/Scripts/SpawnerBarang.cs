using UnityEngine;

public class SpawnerBarang : MonoBehaviour
{
    public GameObject prefabBarang;
    public string namaBarang;

    void Start()
    {
        SpawnSemuaBarang();
    }

    public void SpawnSemuaBarang()
{
    int jumlah = AmbilStok(namaBarang);

    for (int i = 0; i < jumlah; i++)
    {
        GameObject obj = Instantiate(prefabBarang, transform);

        // POSISI UNIK (biar ga numpuk)
        RectTransform rt = obj.GetComponent<RectTransform>();
        float offsetX = Random.Range(-30f, 30f);
        float offsetY = Random.Range(-30f, 30f);
        rt.anchoredPosition += new Vector2(offsetX, offsetY);

        // Setting data item
        DragItem item = obj.GetComponent<DragItem>();
        item.namaBarang = namaBarang;
        item.spawnerAsal = this;
    }
}


    public int AmbilStok(string nama)
    {
        GameManager gm = GameManager.instance;

        switch (nama)
        {
            case "BukuCatatan": return gm.jumlahBukuCatatan;
            case "BukuGrid": return gm.jumlahBukuGrid;
            case "BukuGambar": return gm.jumlahBukuGambar;
            case "PensilKayu": return gm.jumlahPensilKayu;
            case "PensilMekanik": return gm.jumlahPensilMekanik;
            case "Bolpoin": return gm.jumlahBolpoin;
            case "Gunting": return gm.jumlahGunting;
            case "Crayon": return gm.jumlahCrayon;
            case "SpidolWarna": return gm.jumlahSpidolWarna;
            case "Penghapus": return gm.jumlahPenghapus;
            case "Rautan": return gm.jumlahRautan;
            case "Penggaris": return gm.jumlahPenggaris;

            
        }

        return 0;
    }
}
