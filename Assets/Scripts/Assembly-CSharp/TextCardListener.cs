using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class TextCardListener : MonoBehaviour
{
	public string sceneToLoad;

	public AudioClip endingClip;

	public AudioClip[] inputClips;

	private TextCard[] textCards;

	private bool isPlayingEnding;

	private const float END_SCENE_DELAY = 2.5f;

	private void Start()
	{
		textCards = UnityEngine.Object.FindObjectsOfType<TextCard>();
	}

	private void Update()
	{
		if (isPlayingEnding)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < textCards.Length; i++)
		{
			if (!textCards[i].GetComplete())
			{
				flag = false;
			}
		}
		if (flag && !isPlayingEnding)
		{
			if (Input.anyKeyDown)
			{
				isPlayingEnding = true;
				StartCoroutine(EndRoutine());
			}
		}
		else if (Input.anyKeyDown)
		{
			AudioClip clip = inputClips[UnityEngine.Random.Range(0, inputClips.Length - 1)];
			AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, 0.666f);
		}
	}

	private IEnumerator EndRoutine()
	{
		for (int i = 0; i < textCards.Length; i++)
		{
			textCards[i].gameObject.SetActive(value: false);
		}
		AudioSource.PlayClipAtPoint(endingClip, Camera.main.transform.position);
		yield return new WaitForSeconds(2.5f);
		SceneManager.LoadScene(sceneToLoad);
	}
}
