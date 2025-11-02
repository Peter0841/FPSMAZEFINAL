using UnityEngine;
using UnityEngine.UI;
using System.Collections;

using TMPro;

public class HudManager : MonoBehaviour
{
    public static HudManager Instance;

    public Slider healthSlider;
    public TMP_Text ammoText;
    public Slider hungerSlider;
    public TMP_Text currencyText;
    public RawImage minimapImage;
    public Image hitmarker;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        if (hitmarker) hitmarker.gameObject.SetActive(false);
    }

    public void UpdateHealth(int cur, int max)
    {
        if (healthSlider) { healthSlider.maxValue = max; healthSlider.value = cur; }
    }

    public void UpdateAmmo(int cur, int mag)
    {
        if (ammoText) ammoText.text = cur + " / " + mag;
    }

    public void UpdateHunger(float cur, float max)
    {
        if (hungerSlider) hungerSlider.value = cur / max;
    }

    public void UpdateCurrency(int amount)
    {
        if (currencyText) currencyText.text = "Currency: " + amount.ToString();
    }

    public void ShowHitmarker()
    {
        if (hitmarker) StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        hitmarker.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.12f);
        hitmarker.gameObject.SetActive(false);
    }
}