using UnityEngine;
public class FireShake : MonoBehaviour
{
	private Vector3 originalPos;

	private float maxDisp = 1f;

	private void Start()
	{
		originalPos = base.transform.position;
	}

	private void Update()
	{
		base.transform.position = originalPos;
		Vector3 position = base.transform.position;
		position.x += UnityEngine.Random.Range(0f - maxDisp, maxDisp);
		position.y += UnityEngine.Random.Range(0f - maxDisp, maxDisp);
		position.z += UnityEngine.Random.Range(0f - maxDisp, maxDisp);
		base.transform.position = position;
	}
}
