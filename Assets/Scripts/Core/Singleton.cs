using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : Component
{
	public bool AutoUnparentOnAwake = true;
	static bool _isQuitting = false;
	public static T Instance
	{
		get
		{
			// Prevents creation of another instance when accessed to unsubscribe events on app shutdown
			if (_isQuitting)
			{
				return null;
			}

			if (instance == null)
			{
				instance = FindAnyObjectByType<T>();
				if (instance == null)
				{
					GameObject go = new(typeof(T).Name + " (auto-generated)");
					instance = go.AddComponent<T>();
				}
			}

			return instance;
		}
	}

	private void OnApplicationQuit()
	{
		_isQuitting = true;
	}

	protected static T instance;

	/// <summary>
	/// Make sure to call base.Awake() in override if you need Awake.
	/// </summary>
	protected virtual void Awake()
	{
		InitializeSingleton();
	}

	protected virtual void InitializeSingleton()
	{
		if (!Application.isPlaying)
		{
			return;
		}

		if (AutoUnparentOnAwake)
		{
			transform.SetParent(null);
		}

		if (instance == null)
		{
			instance = this as T;
			DontDestroyOnLoad(gameObject);
		}
		else
		{
			if (instance != this)
			{
				Destroy(gameObject);
			}
		}
	}
}