using UnityEngine;
public class KatanaGun : MonoBehaviour
{
	public Transform leftArm;

	private float time;

	private float m_swipeTime;

	private bool m_swiping;

	public AudioClip swing;

	public bool overrideFire;

	private void Start()
	{
		base.transform.parent = leftArm.GetChild(0).GetChild(0).GetChild(0);
		base.transform.localPosition = new Vector3(-0.141f, 0.1f, 0.363f);
		base.transform.localRotation = Quaternion.Euler(12.849f, -207.5f, -261.95f);
		base.transform.localScale = Vector3.one * 3.333333f;
	}

	private void LateUpdate()
	{
		time += Time.deltaTime * (float)(overrideFire ? 1 : 0);
		if (time > 1f && !m_swiping)
		{
			m_swiping = true;
			m_swipeTime = -0.6f;
			AudioSource.PlayClipAtPoint(swing, base.transform.position);
		}
		if (m_swiping)
		{
			m_swipeTime += Time.deltaTime * 8f;
			Quaternion b = Quaternion.Euler(-48f, 152f, -80f);
			Quaternion a = Quaternion.Euler(80f, 315f, 25f);
			leftArm.localRotation = Quaternion.SlerpUnclamped(a, b, Mathf.Clamp(m_swipeTime, -100f, 1.5f));
			if (m_swipeTime >= 3.9f)
			{
				m_swiping = false;
				time = 0f;
			}
		}
	}
}
