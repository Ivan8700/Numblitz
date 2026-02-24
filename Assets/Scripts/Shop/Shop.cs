using System;
using System.Collections.Generic;
using UnityEngine;

public class Shop : Singleton<Shop>
{
	public List<PlayerUpgrade> Upgrades => _upgrades;
	public List<PlayerUpgrade> ActiveUpgrades => _currentlyActiveUpgrades;

	[SerializeField] private List<PlayerUpgrade> _upgrades = new();
	readonly List<PlayerUpgrade> _currentlyActiveUpgrades = new();
	[SerializeField] int _currentCredits = 0;

	public Action<PlayerUpgrade> OnUpgradeAdded;
	public Action<int> OnCreditsChanged;

	protected override void Awake()
	{
		base.Awake();
		ResetCredits();
	}

	public void ResetCredits()
	{
		_currentCredits = 0;
		OnCreditsChanged.Invoke(_currentCredits);
	}

	public void AddCredits(int credits)
	{
		_currentCredits += credits;
		OnCreditsChanged.Invoke(_currentCredits);
	}

	public void SubtractCredits(int credits)
	{
		_currentCredits -= credits;
		OnCreditsChanged.Invoke(_currentCredits);
	}

	void AddUpgrade(PlayerUpgrade upgrade)
	{
		_currentlyActiveUpgrades.Add(upgrade);
		OnUpgradeAdded?.Invoke(upgrade);
	}

	public void BuyUpgrade(PlayerUpgrade upgrade)
	{
		if (!_currentlyActiveUpgrades.Contains(upgrade) && _currentCredits >= upgrade.cost)
		{
			AddUpgrade(upgrade);
			SubtractCredits(upgrade.cost);
			upgrade.Apply();
		}
	}

	public void ApplyUpgrades()
	{
		foreach (PlayerUpgrade upgrade in _currentlyActiveUpgrades)
		{
			upgrade.Apply();
		}
	}
}
