using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PembeliManager : MonoBehaviour
{
    [Header("Prefab & Spawn")]
    public List<GameObject> karakterTemplateList;
    public Transform SpawnPoint;
    public Transform TargetPoint;

    [Header("UI Pesan")]
    public GameObject uiPesanPanel;
    public TextMeshProUGUI jumlahText;
    public Image barangImage;

    [Header("List Barang")]
    public List<Sprite> listBarang;
    public Vector2 jumlahRange = new Vector2(1, 5);

    private GameObject currentPembeli;
    private int jumlahDiminta;
    private int jumlahDiberikan = 0;

    void Start()
    {
        SpawnPembeli();
    }

    public void SpawnPembeli()
    {
        Debug.Log("SpawnPembeli dipanggil");

        uiPesanPanel.SetActive(false); // Sembunyikan UI dulu

        int randomIndex = Random.Range(0, karakterTemplateList.Count);
        GameObject template = karakterTemplateList[randomIndex];
        Debug.Log("Template yang dipilih: " + template.name);

       currentPembeli = Instantiate(template, SpawnPoint.parent); // atau TargetPoint.parent

        currentPembeli.transform.position = SpawnPoint.position;
        currentPembeli.SetActive(true);

        // Acak barang & jumlah
        int barangIndex = Random.Range(0, listBarang.Count);
        jumlahDiminta = Random.Range((int)jumlahRange.x, (int)jumlahRange.y + 1);
        jumlahDiberikan = 0;

        StartCoroutine(MoveToTarget(currentPembeli.transform, barangIndex, jumlahDiminta));
    }

    IEnumerator MoveToTarget(Transform pembeli, int barangIndex, int jumlah)
    {
        float speed = 300f;
        RectTransform pembeliRect = pembeli.GetComponent<RectTransform>();
        RectTransform targetRect = TargetPoint.GetComponent<RectTransform>();
        Vector2 targetPos = targetRect.anchoredPosition;

        while (Vector2.Distance(pembeliRect.anchoredPosition, targetPos) > 1f)
        {
            pembeliRect.anchoredPosition = Vector2.MoveTowards(
                pembeliRect.anchoredPosition,
                targetPos,
                speed * Time.deltaTime
            );

            yield return null;
        }

        // Setelah sampai, tampilkan UI permintaan
        uiPesanPanel.SetActive(true);
        barangImage.sprite = listBarang[barangIndex];
        jumlahText.text = jumlah.ToString();
    }
public bool IsBarangCukup()
{
    return jumlahDiberikan >= jumlahDiminta;
}
public void ProsesKepulanganPembeli()
{
    StartCoroutine(MoveOutAndNext());
}

    public void TambahBarang()
{
    jumlahDiberikan++;
    Debug.Log("Barang diberikan! Jumlah sekarang: " + jumlahDiberikan + " / " + jumlahDiminta);

    jumlahText.text = (jumlahDiminta - jumlahDiberikan).ToString();

    if (IsBarangCukup())
    {
        Debug.Log("Permintaan terpenuhi, pembeli keluar...");
        StartCoroutine(MoveOutAndNext());
    }
}




   IEnumerator MoveOutAndNext()
{
    float speed = 300f;
    RectTransform pembeliRect = currentPembeli.GetComponent<RectTransform>();
    RectTransform spawnRect = SpawnPoint.GetComponent<RectTransform>();
    Vector2 kembaliPos = spawnRect.anchoredPosition;

    while (Vector2.Distance(pembeliRect.anchoredPosition, kembaliPos) > 1f)
    {
        pembeliRect.anchoredPosition = Vector2.MoveTowards(
            pembeliRect.anchoredPosition,
            kembaliPos,
            speed * Time.deltaTime
        );

        yield return null;
    }

    yield return new WaitForSeconds(0.5f);
    Destroy(currentPembeli);
    SpawnPembeli();
}


}
