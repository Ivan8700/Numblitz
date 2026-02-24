using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ShopUI : Singleton<ShopUI>
{
    [SerializeField] private TextMeshProUGUI _creditsText;
    [SerializeField] private Transform _upgradesUIParent;
    [SerializeField] private GameObject _upgradeButtonPrefab;
    [SerializeField] private CanvasGroup _shopCanvasGroup;
    [SerializeField] private float _shopFadeDuration = 0.3f;

    AudioSource _audioSource;

    protected override void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        InitUpgradeButtons();
    }

    void InitUpgradeButtons()
    {
        foreach (PlayerUpgrade upgrade in Shop.Instance.Upgrades)
        {
            GameObject upgradeGO = Instantiate(_upgradeButtonPrefab, _upgradesUIParent);
            UpgradeButtonUI buttonUI = upgradeGO.GetComponent<UpgradeButtonUI>();
            buttonUI.InitUpgrade(upgrade);
        }
    }

    void HandleUpgradeBought(PlayerUpgrade upgrade)
    {
        _audioSource.Stop();
        _audioSource.PlayOneShot(upgrade.upgradeSound);
    }

    void UpdateCreditsUIText(int currentCredits)
    {
        _creditsText.text = $"Credits: {currentCredits}";
    }

    public void OpenShopUI()
    {
        StopAllCoroutines();
        StartCoroutine(nameof(FadeShopUIIn));
    }

    public void CloseShopUI()
    {
        StopAllCoroutines();
        StartCoroutine(nameof(FadeShopUIOut));
    }

    IEnumerator FadeShopUIIn()
    {
        float elapsedTime = 0f;
        while (_shopCanvasGroup.alpha < 1)
        {
            elapsedTime += Time.deltaTime;
            _shopCanvasGroup.alpha = Mathf.Clamp01(elapsedTime / _shopFadeDuration);
            yield return null;
        }

        _shopCanvasGroup.interactable = true;
    }

    IEnumerator FadeShopUIOut()
    {
        float elapsedTime = 0f;
        while (_shopCanvasGroup.alpha > 0)
        {
            elapsedTime += Time.deltaTime;
            _shopCanvasGroup.alpha = Mathf.Clamp01(1 - elapsedTime / _shopFadeDuration);
            yield return null;
        }

        _shopCanvasGroup.interactable = true;
    }

    private void OnEnable()
    {
        Shop.Instance.OnUpgradeAdded += HandleUpgradeBought;
        Shop.Instance.OnCreditsChanged += UpdateCreditsUIText;
    }

    private void OnDisable()
    {
        if (Shop.Instance != null)
        {
            Shop.Instance.OnUpgradeAdded -= HandleUpgradeBought;
            Shop.Instance.OnCreditsChanged -= UpdateCreditsUIText;
        }
    }
}
