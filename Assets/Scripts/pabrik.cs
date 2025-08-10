using UnityEngine;
using UnityEngine.SceneManagement;

public class KategoriSwitcher : MonoBehaviour
{
    public GameObject panelBuku;
    public GameObject panelAlatTulis;
    public GameObject panelAlatKreasi;
    public GameObject panelLainnya;

    public void TampilBuku()
    {
        panelBuku.SetActive(true);
        panelAlatTulis.SetActive(false);
        panelAlatKreasi.SetActive(false);
        panelLainnya.SetActive(false);
    }

    public void TampilAlatTulis()
    {
        panelBuku.SetActive(false);
        panelAlatTulis.SetActive(true);
        panelAlatKreasi.SetActive(false);
        panelLainnya.SetActive(false);
    }

    public void TampilAlatKreasi()
    {
        panelBuku.SetActive(false);
        panelAlatTulis.SetActive(false);
        panelAlatKreasi.SetActive(true);
        panelLainnya.SetActive(false);
    }

    public void TampilLainnya()
    {
        panelBuku.SetActive(false);
        panelAlatTulis.SetActive(false);
        panelAlatKreasi.SetActive(false);
        panelLainnya.SetActive(true);
    }

    public void KembaliKeToko()
{
    SceneManager.LoadScene("toko");
}

}
