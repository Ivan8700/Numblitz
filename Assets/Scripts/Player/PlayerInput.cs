using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerInput : Singleton<PlayerInput>
{
	public class InputActionNames
	{
		public const string Rotation = "Rotation";
		public const string Fire = "Fire";
		public const string Ability = "Ability";
	}

	public InputActionAsset inputActions;

	InputAction RotationInputAction { get; set; }
	public InputAction FireInputAction { get; private set; }
	public Dictionary<InputAction, int> AbilityActionMapping { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		RotationInputAction = inputActions.FindAction(InputActionNames.Rotation);
		FireInputAction = inputActions.FindAction(InputActionNames.Fire);
		PopulateAbilityActions();

		SetActiveAllGameplayControls(true);
	}

	// Add input actions to a dictionary based on their name
	private void PopulateAbilityActions()
	{
		AbilityActionMapping = new();
		for (int i = 0; i < 10; i++)
		{
			InputAction abilityInputAction = inputActions.FindAction($"{InputActionNames.Ability}{i}");
			if (abilityInputAction != null)
			{
				AbilityActionMapping.Add(abilityInputAction, i);
			}
		}
	}

	public void SetActiveAllGameplayControls(bool value)
	{
		if (value)
		{
			RotationInputAction.Enable();
			FireInputAction.Enable();
			foreach (InputAction action in AbilityActionMapping.Keys)
			{
				action.Enable();
			}
		}
		else
		{
			RotationInputAction.Disable();
			FireInputAction.Disable();
			foreach (InputAction action in AbilityActionMapping.Keys)
			{
				action.Disable();
			}
		}
	}

	public float GetRotationInput()
	{
		if (RotationInputAction != null)
		{
			return RotationInputAction.ReadValue<float>();
		}
		else
		{
			return 0f;
		}
	}

	public int GetAbilityInput()
	{
		foreach (KeyValuePair<InputAction, int> pair in AbilityActionMapping)
		{
			if (pair.Key.WasPressedThisFrame())
			{
				return pair.Value;
			}
		}

		return -1;
	}
}

