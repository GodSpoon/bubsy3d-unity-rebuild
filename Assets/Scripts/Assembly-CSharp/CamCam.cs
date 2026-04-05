using UnityEngine;
public class CamCam : MonoBehaviour
{
	public Transform target;

	public float distance = 3f;

	public float height = 3f;

	public float damping = 5f;

	public bool smoothMovement = true;

	public bool smoothRotation = true;

	public float rotationDamping = 10f;

	public Vector3 targetOffset;

	public Vector3 fakeForward;

	private float lastD;

	private Vector3 lastBugsPos;

	private Quaternion lastBugsRot;

	private string lastMatName = "None";

	private Vector3 tOffset;

	private float tHeight;

	private float heightLerpMult = 1f;

	private Quaternion m_cameraShakeRotation;

	private Vector3 m_cameraShakePosition;

	private float m_cameraShakeFrequency;

	private float m_cameraShakeAmplitude;

	private float m_cameraShakeTime;

	private void Start()
	{
		if (!target.gameObject.activeInHierarchy)
		{
			target = VarShare.playerTrans;
		}
		if (VarShare.gunMode)
		{
			target = VarShare.FindTransform(target, "head");
			distance = 0.25f;
			height = target.transform.localScale.y * 0.15f;
			targetOffset = Vector3.up * height;
		}
		if (VarShare.isoBubsy)
		{
			height = 38f;
			distance = 36f;
			Camera component = GetComponent<Camera>();
			component.orthographic = true;
			component.orthographicSize = 10f;
		}
		lastD = distance;
		AudioListener component2 = GetComponent<AudioListener>();
		if (component2 != null && component2.enabled && UnityEngine.Object.FindObjectsOfType(typeof(AudioListener)).Length > 1)
		{
			Debug.LogError("too many audio listeners wow");
			component2.enabled = false;
		}
		tOffset = targetOffset;
		tHeight = height;
	}

	private void LateUpdate()
	{
		Vector3 b = targetOffset;
		float num = height;
		if (Physics.gravity.y > 0f)
		{
			b.y *= -0.15f;
			num *= -0.5f;
		}
		tOffset = Vector3.Lerp(tOffset, b, Time.deltaTime * heightLerpMult);
		tHeight = Mathf.SmoothStep(tHeight, num, Time.deltaTime * heightLerpMult);
		RaycastHit hitInfo = default(RaycastHit);
		string text = "None";
		float num2 = lastD;
		if (Physics.Raycast(target.position + tOffset, base.transform.position - (target.position + tOffset), out hitInfo, distance))
		{
			num2 = Mathf.Clamp(hitInfo.distance - 0.2f, 0.3f, distance);
			if (hitInfo.transform.GetComponent<Renderer>() != null)
			{
				text = hitInfo.transform.name;
			}
			else
			{
				text = "None";
				if (hitInfo.transform.CompareTag("Player") || hitInfo.transform.name == "pasted__pCube204")
				{
					num2 = distance;
				}
			}
		}
		else
		{
			num2 = distance;
			text = "None";
		}
		lastBugsPos = target.position;
		lastBugsRot = target.rotation;
		num2 = (lastD = Mathf.Lerp(lastD, num2, (text.StartsWith("tree") || text.StartsWith("fan")) ? Time.deltaTime : 0.5f));
		lastMatName = text;
		float num3 = Vector3.Dot(fakeForward, target.forward) * -1f + 1f;
		float num4 = 1f;
		fakeForward = Vector3.Lerp(fakeForward, target.forward, Time.deltaTime * damping * num4).normalized;
		Debug.DrawRay(target.position + tOffset, base.transform.position - (target.position + tOffset), Color.red, 1f);
		base.transform.position = target.position + new Vector3(0f, tHeight, 0f) - fakeForward * num2;
		base.transform.LookAt(target.position + tOffset, target.up);
		UpdateCameraShake();
		Vector3 cameraShakePosition = m_cameraShakePosition;
		cameraShakePosition[0] *= -1f;
		cameraShakePosition[1] *= -1f;
		Matrix4x4 matrix4x = Matrix4x4.TRS(cameraShakePosition, m_cameraShakeRotation, new Vector3(1f, 1f, -1f));
		GetComponent<Camera>().worldToCameraMatrix = matrix4x * base.transform.worldToLocalMatrix;
	}

	public void SetTHeight(float newheight)
	{
		heightLerpMult = newheight;
	}

	public void Shake(float frequency, float amplitude)
	{
		m_cameraShakeFrequency += frequency;
		m_cameraShakeAmplitude += amplitude;
	}

	private void UpdateCameraShake()
	{
		if (Input.GetKeyDown(KeyCode.H))
		{
			Shake(9.5f, 0.5f);
		}
		m_cameraShakeTime += Time.deltaTime * (m_cameraShakeFrequency * 2f + 1f);
		if (m_cameraShakeTime > 1000f && m_cameraShakeFrequency <= 0f)
		{
			m_cameraShakeTime = 0f;
		}
		float cameraShakeTime = m_cameraShakeTime;
		float num = 30f * m_cameraShakeAmplitude;
		m_cameraShakeRotation = Quaternion.Euler(P(cameraShakeTime + 2.1f, cameraShakeTime + 0.1f) * num, P(cameraShakeTime + 12.1f, cameraShakeTime + 1.1f) * num, P(cameraShakeTime + 0.1f, cameraShakeTime + 0.9f) * num);
		cameraShakeTime += 1.4f;
		m_cameraShakePosition = new Vector3(P(cameraShakeTime + 2.1f, cameraShakeTime + 0.1f), P(cameraShakeTime + 12.1f, cameraShakeTime + 1.1f), P(cameraShakeTime + 0.1f, cameraShakeTime + 0.9f)) * m_cameraShakeAmplitude;
		m_cameraShakeFrequency = Mathf.Clamp(m_cameraShakeFrequency - Time.deltaTime * 2f, 0f, m_cameraShakeFrequency);
		m_cameraShakeAmplitude = Mathf.Clamp(m_cameraShakeAmplitude - Time.deltaTime * 1f, 0f, m_cameraShakeAmplitude);
	}

	private float P(float x, float y)
	{
		return Mathf.PerlinNoise(x, y) - 0.5f;
	}
}
