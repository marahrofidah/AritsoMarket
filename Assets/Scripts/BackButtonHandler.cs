using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButtonHandler : MonoBehaviour
{
    public void KembaliKeGudang()
    {
        SceneManager.LoadScene("Gudang"); // Ganti "Gudang" dengan nama scene kamu
    }
}
