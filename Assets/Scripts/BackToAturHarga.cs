using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToAturHarga : MonoBehaviour
{
    // Fungsi ini akan dipanggil saat tombol diklik
    public void KembaliKeAturHarga()
    {
        SceneManager.LoadScene("AturHarga");
    }
}
