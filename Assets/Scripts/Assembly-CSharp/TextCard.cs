using UnityEngine;
using System.Collections.Generic;
public class TextCard : MonoBehaviour
{
	public string text;

	public TextMesh textMesh;

	public AudioClip[] sounds;

	public float speedMult = 1f;

	private List<GameObject> texts;

	private float timer;

	private int m_textsIndex;

	private float countDownSpeed = 1f;

	private void Start()
	{
		AudioListener.volume = 1f;
		texts = new List<GameObject>();
		for (int i = 0; i < text.Length; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(textMesh.gameObject);
			TextMesh component = gameObject.GetComponent<TextMesh>();
			component.text = text.Substring(i, 1);
			gameObject.transform.position = base.transform.position + Vector3.right * i * 0.75f;
			gameObject.transform.SetParent(base.transform);
			gameObject.SetActive(value: false);
			texts.Add(gameObject);
		}
		texts.Shuffle();
		timer = UnityEngine.Random.Range(1.2f, 2f) * speedMult;
	}

	private void Update()
	{
		if (Application.isEditor && Input.GetKeyDown(KeyCode.Return))
		{
			for (int i = 0; i < texts.Count; i++)
			{
				texts[i].SetActive(value: true);
			}
			timer = 0f;
			m_textsIndex = texts.Count;
		}
		timer -= Time.deltaTime * countDownSpeed;
		if (m_textsIndex >= texts.Count || !(timer < 0f))
		{
			return;
		}
		timer = UnityEngine.Random.Range(1.8f, 2.3f) * speedMult;
		AudioSource.PlayClipAtPoint(sounds[UnityEngine.Random.Range(0, sounds.Length)], texts[m_textsIndex].transform.position);
		texts[m_textsIndex++].SetActive(value: true);
		if (m_textsIndex < texts.Count)
		{
			texts[m_textsIndex++].SetActive(value: true);
			if (m_textsIndex < texts.Count)
			{
			}
		}
	}

	public bool GetComplete()
	{
		return m_textsIndex >= texts.Count;
	}
}
