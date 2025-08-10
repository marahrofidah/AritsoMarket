using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DiskonUI : MonoBehaviour
{
    public Image gambarBarang;
    public TMP_Text hargaHETText;

    void Start()
    {
        var data = ItemDataManager.Instance?.dataTerpilih;

        if (data == null)
        {
            Debug.LogError("Data barang tidak tersedia di DiskonUI");
            return;
        }

        gambarBarang.sprite = data.gambarBarang;
        hargaHETText.text = "Rp. " + data.hargaHET.ToString("N0");
    }
    public void SetDiskon(int persen)
    {
        ItemDataManager.Instance.dataTerpilih.persenDiskon = persen;

        // Pindah ke MiniGame
        SceneManager.LoadScene("MiniGame");
    }
}
