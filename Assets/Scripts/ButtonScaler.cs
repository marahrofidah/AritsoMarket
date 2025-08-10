using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class ButtonScalerSmooth : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public static ButtonScalerSmooth selectedButton = null;

    private Vector3 originalScale;
    public Vector3 hoverScale = new Vector3(1.1f, 1.1f, 1.1f);
    public Vector3 selectedScale = new Vector3(1.2f, 1.2f, 1.2f);
    public float transitionSpeed = 10f;

    private Coroutine scaleCoroutine;
    private bool isHovered = false;
    private bool isSelected = false;

    private void Start()
    {
        originalScale = transform.localScale;
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        // Deselect tombol sebelumnya
        if (selectedButton != null && selectedButton != this)
        {
            selectedButton.Deselect();
        }

        if (!isSelected)
        {
            isSelected = true;
            selectedButton = this;
            StartScaling(selectedScale);
        }
        else
        {
            Deselect();
        }
    }

    public void Deselect()
    {
        isSelected = false;
        if (isHovered)
            StartScaling(hoverScale);
        else
            StartScaling(originalScale);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        if (!isSelected)
        {
            StartScaling(hoverScale);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        if (!isSelected)
        {
            StartScaling(originalScale);
        }
    }

    private void StartScaling(Vector3 target)
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);
        scaleCoroutine = StartCoroutine(ScaleTo(target));
    }

    private IEnumerator ScaleTo(Vector3 target)
    {
        while (Vector3.Distance(transform.localScale, target) > 0.01f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, target, Time.deltaTime * transitionSpeed);
            yield return null;
        }
        transform.localScale = target;
    }
}
