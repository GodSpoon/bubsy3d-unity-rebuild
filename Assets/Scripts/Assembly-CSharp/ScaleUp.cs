using UnityEngine;
public class ScaleUp : MonoBehaviour
{
	private Vector3 origVec;

	private float t;

	private float m1;

	private float m2;

	private void Awake()
	{
		origVec = base.transform.localScale;
		base.transform.localScale = Vector3.one * 0.001f;
		m1 = base.transform.localScale.magnitude;
		m2 = origVec.magnitude;
	}

	private void Update()
	{
		float num = Mathf.PingPong(Mathf.Clamp01(t), 0.9f);
		base.transform.localScale = origVec.normalized * Mathf.SmoothStep(m1, m2, num);
		t += Time.deltaTime * 1.5f;
	}
}
