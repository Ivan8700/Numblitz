using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrades/Player Upgrade")]
public class PlayerUpgrade : ScriptableObject
{
	public UpgradeType type;
	public float value;
	public int cost;
	public Sprite backgroundImage;
	public string upgradeDescription;
	public AudioClip upgradeSound;

	public enum UpgradeType
	{
		RotationSpeed,
		ProjectileSpeed,
		AdditionalTower
	}

	public void Apply()
	{
		MockPlayerController player = FindAnyObjectByType<MockPlayerController>();
		switch (type)
		{
			case UpgradeType.RotationSpeed:
				player.UpgradeRotationSpeed(value);
				break;
			case UpgradeType.ProjectileSpeed:
				player.UpgradeProjectileSpeed(value);
				break;
			case UpgradeType.AdditionalTower:
				GameManager.Instance.SpawnAdditionalTower();
				break;
		}
	}
}