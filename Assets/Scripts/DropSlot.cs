using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class DropSlot : MonoBehaviour, IDropHandler
{
    public TMP_Text teksPilihan;
    public MiniGameDiskonUI diskonUI;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        if (dropped != null)
        {
            dropped.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;

            TMP_Text hargaText = dropped.GetComponentInChildren<TMP_Text>();
            if (hargaText != null)
            {
                int hargaUser = int.Parse(hargaText.text, System.Globalization.NumberStyles.AllowThousands);
                diskonUI.CekJawaban(hargaUser);
            }
        }
    }
}
