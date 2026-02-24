using UnityEngine;

public class MockPlayerController : MonoBehaviour
{
	[SerializeField] private float rotationSpeed = 360f; // Degrees per second
	[SerializeField] private LayerMask boardLayer;

	[SerializeField] GameObject projectilePrefab;
	[Header("Shooting Settings")]
	[SerializeField] float shoot_delay = 0.25f;
	private float shootTimer = 0f;
	[SerializeField] float projectileSpeed = 10f;

	[Header("Projectile spawning location")]
	[SerializeField] Transform muzzlePoint;

	[Header("Effects")]	
	[SerializeField] private ParticleSystem muzzleFlash;
	[SerializeField] private Animator cannonAnimator;

	[Header("Cogwheel Animation")]
	[SerializeField] private Transform cogwheelTransform;
	[SerializeField] private float cogRotationSpeedMultiplier = 5f;
	private float lastTowerYRotation;


	private void Start()
	{
		lastTowerYRotation = transform.eulerAngles.y;
	}
	void Update()
	{
		if (shootTimer > 0f)
			shootTimer -= Time.deltaTime;
		if (PlayerInput.Instance.FireInputAction.WasPressedThisFrame() && shootTimer <= 0f)
		{
			RunParticle();
			RunAnimation();
			ShootProjectile();
			shootTimer = shoot_delay;  // reset cooldown
		}

		HandleMouseRotation();

		// Check for ability selection input
		int abilityIndex = PlayerInput.Instance.GetAbilityInput();
		if (abilityIndex >= 0)
		{
			Debug.Log($"Selecting ability {abilityIndex}");
			GameManager.Instance.SelectAbilityInUi(abilityIndex);
		}
	}
	private void HandleMouseRotation()
	{
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

		if (Physics.Raycast(ray, out RaycastHit hit, 100f, boardLayer))
		{
			Vector3 dir = hit.point - transform.position;
			dir.y = 0f;

			if (dir.sqrMagnitude < 0.0001f)
				return;

			Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);

			transform.rotation = Quaternion.RotateTowards(
				transform.rotation,
				targetRot,
				rotationSpeed * Time.deltaTime
			);
		}
	}

	//instantiates a projectile with offset from the player to fly forward
	void ShootProjectile()
	{
		if (projectilePrefab == null)
		{
			Debug.LogError("No projectile prefab assigned!");
			return;
		}

		GameObject projectile = Instantiate(
			projectilePrefab,
			muzzlePoint.position,
			muzzlePoint.rotation
		);

		// Modify his default speed to the player's serialized field value
		ProjectileScript mover = projectile.GetComponent<ProjectileScript>();
		if (mover != null)
			mover.SetSpeed(projectileSpeed);

		// SET THE PROJECTILE NUMBER
		GameManager g = GameManager.Instance;
		if (!g.HasProjectiles())
		{
			Debug.Log("No projectiles left!");
			return;
		}

		int number_generated;
		int proj_num = g.GetTopProjectile();
		mover.SetNumber(proj_num);
		Debug.Log("Shooting projectile number : " + proj_num);
		g.PopTopProjectile();
		if (g.duplicated == false) // default case
		{
			number_generated = g.GenerateNewProjectile();
			g.stackHudGenerator.UpdateHUD(number_generated);
		}
		else //Duplicate ability activated
		{
			g.stackHudGenerator.DestroyNumberBoxAtIndex(0);
			g.stackHudGenerator.ModifyGlowOfNumberBoxAtIndex(0, 1, 0.3f);
			g.stackHudGenerator.ModifyGlowOfNumberBoxAtIndex(1, 0.42f, 0.1f);
			g.duplicated = false;
		}

	}

	public void UpgradeProjectileSpeed(float newSpeed)
	{
		projectileSpeed = newSpeed;
	}

	public void UpgradeRotationSpeed(float newRotationSpeed)
	{
		rotationSpeed = newRotationSpeed;
	}
	private void RunParticle()
    {
		if (muzzleFlash != null)
		{
			muzzleFlash.Play();
		}
	}
	private void RunAnimation()
    {
		if (cannonAnimator != null)
		{
			cannonAnimator.SetTrigger("Shoot");
		}
	}
	private void HandleCogwheelRotation()
	{
		if (cogwheelTransform == null) return;

		float currentYRotation = transform.eulerAngles.y;

		float deltaRotation = Mathf.DeltaAngle(lastTowerYRotation, currentYRotation); //how much we rotated (current - last tower)

		// If delta is positive (Right), rotation is negative (Clockwise)
		// If delta is negative (Left), rotation is positive (Counter-Clockwise)
		float cogSpinAmount = -deltaRotation * cogRotationSpeedMultiplier;

		cogwheelTransform.Rotate(Vector3.up * cogSpinAmount, Space.Self);
		lastTowerYRotation = currentYRotation;
	}
}
