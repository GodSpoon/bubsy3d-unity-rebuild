using UnityEngine;
public class FrogSounds : MonoBehaviour
{
	private void Start()
	{
		GetComponent<AudioSource>().time = UnityEngine.Random.Range(0f, GetComponent<AudioSource>().clip.length);
		GetComponent<AudioSource>().pitch = 0.5f / base.transform.localScale.magnitude;
	}
}
