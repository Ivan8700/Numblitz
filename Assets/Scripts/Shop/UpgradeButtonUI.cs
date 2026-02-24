using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class UpgradeButtonUI : MonoBehaviour
{
	[Header("UI References")]
	[SerializeField] private TextMeshProUGUI _nameText;
	[SerializeField] private Image _backgroundImage;

	Button _button;
	PlayerUpgrade _upgrade;


	private void Start()
	{
		_button = GetComponent<Button>();
		_button.onClick.AddListener(OnPurchaseClicked);
	}

	public void InitUpgrade(PlayerUpgrade upgrade)
	{
		_upgrade = upgrade;
		ResetUI();
	}

	private void OnEnable()
	{
		Shop.Instance.OnUpgradeAdded += ConfirmPurchase;
	}

	private void OnDisable()
	{
		if (Shop.Instance != null)
		{
			Shop.Instance.OnUpgradeAdded -= ConfirmPurchase;
		}
	}

	public void OnPurchaseClicked()
	{
		if (_upgrade != null)
		{
			Shop.Instance.BuyUpgrade(_upgrade);
		}
	}

	public void ConfirmPurchase(PlayerUpgrade upgrade)
	{
		if (upgrade.upgradeDescription != _upgrade.upgradeDescription)
		{
			return;
		}

		if (_nameText != null)
		{
			if (Shop.Instance.ActiveUpgrades.Contains(_upgrade))
			{
				_nameText.text = $"{_upgrade.upgradeDescription}:\n (PURCHASED)";
			}
			else
			{
				_nameText.text = $"{_upgrade.upgradeDescription}:\n ({_upgrade.cost} credits)";
			}
		}

		if (_button != null)
		{
			_button.interactable = false;
		}
	}

	public void ResetUI()
	{
		if (_button != null)
		{
			_button.interactable = true;
		}

		if (_upgrade != null && _backgroundImage != null)
		{
			_backgroundImage.sprite = _upgrade.backgroundImage;
		}

		if (_nameText != null)
		{
			_nameText.text = $"{_upgrade.upgradeDescription}:\n ({_upgrade.cost} Credits)";
		}
	}
}