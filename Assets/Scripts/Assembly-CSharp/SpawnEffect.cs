using UnityEngine;
public class SpawnEffect : MonoBehaviour
{
	private float spinMult = 50f;

	public Transform ex;

	private float maxTime = 3.15f;

	private void Start()
	{
		ex.localScale = new Vector3(0.01f, 0.01f, 0.01f);
	}

	private void Update()
	{
		if (maxTime > 0f && ex.localScale.x < 1f)
		{
			ex.localScale *= 1.1f;
		}
		maxTime -= 1f * Time.deltaTime;
		ex.Rotate(0f, spinMult, 0f);
		if (spinMult > 0f)
		{
			spinMult -= 20f * Time.deltaTime;
		}
		if (maxTime < 0f)
		{
			ex.localScale *= 0.75f;
			if (ex.localScale.x < 0.01f)
			{
				UnityEngine.Object.DestroyImmediate(base.gameObject);
			}
		}
	}
}
