using UnityEngine;
using UnityEngine.SceneManagement;
public class FireTransition : MonoBehaviour
{
	public float timeTillNextScene;

	private float timer;

	public Transform skull;

	private void Start()
	{
		timer = timeTillNextScene;
	}

	private void Update()
	{
		if (timer > 0f)
		{
			timer -= 1f * Time.deltaTime;
		}
		else
		{
			SceneManager.LoadScene("bees");
		}
		skull.Translate(0f, 0.075f, 0f);
	}
}
