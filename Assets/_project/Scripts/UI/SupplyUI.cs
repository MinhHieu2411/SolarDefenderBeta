
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SupplyUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] GameObject _supplyPanel;
    [SerializeField] TMP_Text _supplyText;
    [SerializeField] Image _progressFill;

    private void Awake()
    {
        Hide();
    }

    public void Show()
    {
        _supplyPanel.SetActive(true);

        _supplyText.text = "RESUPPLYING...";
        _progressFill.fillAmount = 0f;
    }

    public void UpdateProgress(float progress)
    {
        _progressFill.fillAmount = Mathf.Clamp01(progress);
    }

    public void Complete()
    {
        _progressFill.fillAmount = 1f;
        _supplyText.text = "RESUPPLY COMPLETE!!!";
    }

    public void Hide()
    {
        _supplyPanel.SetActive(false);
    }
}
