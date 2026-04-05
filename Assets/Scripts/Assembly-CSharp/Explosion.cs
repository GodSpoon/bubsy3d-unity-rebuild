using UnityEngine;
public class Explosion : MonoBehaviour
{
	private ExplosionMat m_expo;

	public AnimationCurve growthCurve;

	public AnimationCurve alphaCurve;

	private float m_time;

	private Light m_light;

	private void Start()
	{
		m_light = GetComponent<Light>();
		m_expo = GetComponent<ExplosionMat>();
		base.transform.localScale = Vector3.one * 0.01f;
	}

	private void Update()
	{
		m_time += Time.deltaTime;
		float num = growthCurve.Evaluate(m_time);
		base.transform.localScale = Vector3.one * num * 6f;
		m_expo._alpha = alphaCurve.Evaluate(m_time);
		m_expo._alpha = Mathf.Clamp01(m_expo._alpha);
		m_light.intensity = num * 8f * m_expo._alpha;
		if ((double)m_time > 1.2)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
