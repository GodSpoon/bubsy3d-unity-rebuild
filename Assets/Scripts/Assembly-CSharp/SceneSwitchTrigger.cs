using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneSwitchTrigger : MonoBehaviour
{
	public string sceneName;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") || other.name.StartsWith("bubsy"))
		{
			SceneManager.LoadScene(sceneName);
		}
	}
}
