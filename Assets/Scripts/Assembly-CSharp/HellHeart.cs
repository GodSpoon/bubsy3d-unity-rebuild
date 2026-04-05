using UnityEngine;
using UnityEngine.SceneManagement;
public class HellHeart : MonoBehaviour
{
	public Renderer hiddenSkull;

	private int ticker;

	private void Start()
	{
		hiddenSkull.enabled = false;
	}

	private void Update()
	{
		if (ticker > 10)
		{
			hiddenSkull.transform.localRotation = UnityEngine.Random.rotation;
			hiddenSkull.transform.localScale *= 1.01f;
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.CompareTag("Player") && c.name.StartsWith("ghost"))
		{
			Invoke("GhostSwitch", 2f);
		}
	}

	private void OnTriggerStay(Collider c)
	{
		if (c.CompareTag("Player"))
		{
			base.transform.Translate(0f, 0f, -0.5f);
			ticker++;
		}
		if (ticker > 2)
		{
			hiddenSkull.enabled = true;
			GetComponent<Renderer>().enabled = false;
			if (!GetComponent<AudioSource>().isPlaying)
			{
				GetComponent<AudioSource>().Play();
			}
		}
	}

	private void GhostSwitch()
	{
		int num = PlayerPrefs.GetInt("ghostLevel", 0);
		PlayerPrefs.SetInt("ghostLevel", num + 1);
		SceneManager.LoadScene("bubsyland");
	}
}
