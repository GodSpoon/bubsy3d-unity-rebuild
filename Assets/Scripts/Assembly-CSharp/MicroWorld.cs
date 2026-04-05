using UnityEngine;
public class MicroWorld : MonoBehaviour
{
	private CamCam m_camCam;

	private float m_defaultDistance;

	private float m_defaultHeight;

	private Vector3 m_defaultTargetOffset;

	private CharacterController m_controller;

	private float m_defaultSkinDepth;

	private float m_defaultStepOffset;

	private Transform m_bubsy;

	private Vector3 m_defaultScale;

	public Transform[] m_regions;

	private OBB[] m_obbs;

	private float m_srinkTime;

	private Vector3 m_lastPos;

	public float microDistance = 0.25f;

	public float microCameraHeight = 0.01f;

	public float microScale = 0.01f;

	public Vector3 microCameraOffset;

	public float limitedMove = 0.1f;

	public float microSkinWidth = 0.1f;

	public float microStepOffset = 0.03f;

	public float time;

	public AudioClip clip;

	public AudioClip clipFlip;

	private void Start()
	{
		m_obbs = new OBB[m_regions.Length];
		for (int i = 0; i < m_regions.Length; i++)
		{
			m_regions[i].GetComponent<MeshRenderer>().enabled = false;
			m_obbs[i] = new OBB(m_regions[i].GetComponent<MeshRenderer>().bounds, m_regions[i]);
		}
	}

	private void Update()
	{
		if (m_camCam == null)
		{
			m_camCam = UnityEngine.Object.FindObjectOfType<CamCam>();
			m_defaultDistance = m_camCam.distance;
			m_defaultHeight = m_camCam.height;
			m_defaultTargetOffset = m_camCam.targetOffset;
		}
		if (m_bubsy == null)
		{
			m_bubsy = VarShare.playerTrans;
			m_defaultScale = m_bubsy.localScale;
			m_controller = m_bubsy.GetComponent<CharacterController>();
			m_defaultSkinDepth = m_controller.skinWidth;
			m_defaultStepOffset = m_controller.stepOffset;
		}
		bool flag = false;
		Debug.DrawLine(m_bubsy.position, m_bubsy.position + Vector3.up, Color.blue);
		for (int i = 0; i < m_obbs.Length; i++)
		{
			if (OBB.Contains(m_bubsy.position, m_obbs[i]))
			{
				flag = true;
				if (m_srinkTime <= 0f)
				{
					AudioSource.PlayClipAtPoint(clip, m_bubsy.transform.position);
				}
				m_srinkTime += Time.deltaTime * 2f;
			}
		}
		if (m_srinkTime >= 1f && !flag)
		{
			AudioSource.PlayClipAtPoint(clipFlip, m_bubsy.transform.position);
		}
		m_srinkTime -= Time.deltaTime;
		m_srinkTime = Mathf.Clamp01(m_srinkTime);
		VarShare.microWorldTime = m_srinkTime;
		m_camCam.distance = Mathf.Lerp(m_defaultDistance, microDistance, m_srinkTime);
		m_camCam.height = Mathf.Lerp(m_defaultHeight, microCameraHeight, m_srinkTime);
		m_camCam.SetTHeight(5f);
		m_camCam.targetOffset = Vector3.Lerp(m_defaultTargetOffset, microCameraOffset, m_srinkTime);
		m_bubsy.localScale = Vector3.Lerp(m_defaultScale, Vector3.one * microScale, m_srinkTime);
		m_controller.skinWidth = Mathf.Lerp(m_defaultSkinDepth, microSkinWidth, m_srinkTime);
		m_controller.stepOffset = Mathf.Lerp(m_defaultStepOffset, microStepOffset, m_srinkTime);
	}
}
