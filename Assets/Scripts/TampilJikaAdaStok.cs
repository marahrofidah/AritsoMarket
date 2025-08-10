using UnityEngine;

public class TampilJikaAdaStok : MonoBehaviour
{
    public string namaBarang;

    void Update()
    {
        if (GameManager.instance == null) return;

        bool adaStok = CekStok(namaBarang);
        gameObject.SetActive(adaStok);
    }

    bool CekStok(string nama)
    {
        GameManager gm = GameManager.instance;
        switch (nama)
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
        }
        return false;
    }
}
