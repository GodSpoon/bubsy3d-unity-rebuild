using UnityEngine;
public class Escaper : MonoBehaviour
{
	private static bool _hasInit;

	private void Awake()
	{
		if (_hasInit)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		_hasInit = true;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Screen.fullScreen = !Screen.fullScreen;
		}
	}
}
