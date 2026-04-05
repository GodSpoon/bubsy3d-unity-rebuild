using UnityEngine;
public class LavaEffect : MonoBehaviour
{
	public float amplitudeX = 10f;

	public float amplitudeY = 5f;

	public float omegaX = 1f;

	public float omegaY = 5f;

	public float index;

	private float origScale;

	private void Start()
	{
		origScale = base.transform.localScale.z;
	}

	private void Update()
	{
		index += Time.deltaTime;
		float x = amplitudeX * Mathf.Cos(omegaX * index);
		float y = amplitudeY * Mathf.Sin(omegaY * index);
		base.transform.localPosition = new Vector3(x, y, 0f);
		float num = amplitudeY * Mathf.Sin(0.25f * index);
		Vector3 localScale = base.transform.localScale;
		localScale.x = (amplitudeY + num) * origScale / 10f + origScale / 2f;
		localScale.z = (amplitudeY + num) * origScale / 10f + origScale / 2f;
		base.transform.localScale = localScale;
	}
}
