using UnityEngine;
public class UziGun : MonoBehaviour
{
	private Transform[] m_bullets;

	private float[] m_bulletTimes;

	private Vector3[] m_bulletTargets;

	private Vector3[] m_bulletStart;

	public AudioClip[] shotSounds;

	private AudioSource m_audioSource;

	private CamCam m_camCam;

	public bool shake = true;

	public Material mat;

	public float fireRate = 0.12f;

	private float m_fireTimer;

	private int m_currentBulletIndex;

	private DarkBubsyBarn m_darkBubsyBarn;

	public Transform rightArm;

	public bool dontShoot;

	public MeshRenderer[] renderers;

	private ToStoneCutscene m_cutScene;

	public bool overrideFire;

	private void Start()
	{
		m_cutScene = UnityEngine.Object.FindObjectOfType<ToStoneCutscene>();
		base.transform.parent = rightArm.GetChild(0).GetChild(0).GetChild(0);
		base.transform.localPosition = new Vector3(0.05f, -0.36f, -0.27f);
		base.transform.localRotation = Quaternion.Euler(-307.8f, 451.817f, 62.1f);
		base.transform.localScale = Vector3.one * 3.33f;
		WeaponManager weaponManager = UnityEngine.Object.FindObjectOfType<WeaponManager>();
		if (weaponManager == null)
		{
			weaponManager = base.transform.parent.gameObject.AddComponent<WeaponManager>();
		}
		weaponManager.uzi = this;
		m_audioSource = GetComponent<AudioSource>();
		m_camCam = UnityEngine.Object.FindObjectOfType<CamCam>();
		m_darkBubsyBarn = UnityEngine.Object.FindObjectOfType<DarkBubsyBarn>();
		m_bullets = new Transform[7];
		m_bulletTimes = new float[m_bullets.Length];
		m_bulletTargets = new Vector3[m_bullets.Length];
		m_bulletStart = new Vector3[m_bullets.Length];
		for (int i = 0; i < m_bullets.Length; i++)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.transform.localScale = Vector3.one * 0.05f + Vector3.forward;
			gameObject.GetComponent<Renderer>().sharedMaterial = mat;
			gameObject.name = "BoomVolumeGun";
			gameObject.GetComponent<Collider>().isTrigger = true;
			Light light = gameObject.AddComponent<Light>();
			light.type = LightType.Point;
			m_bullets[i] = gameObject.transform;
			m_bulletTimes[i] = -1f;
		}
	}

	private void LateUpdate()
	{
		Quaternion b = Quaternion.Euler(354f, 1.5f, 138.76f);
		rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, b, 0.8f) * Quaternion.Euler(0f, -90f, 0f);
	}

	private void Update()
	{
		if (m_darkBubsyBarn == null && overrideFire)
		{
			m_darkBubsyBarn = UnityEngine.Object.FindObjectOfType<DarkBubsyBarn>();
		}
		m_fireTimer += Time.deltaTime * (float)((!dontShoot) ? 1 : 0) * (float)(overrideFire ? 1 : 0);
		if (m_fireTimer > fireRate)
		{
			m_fireTimer = 0f;
			m_bulletTimes[m_currentBulletIndex] = 0.008f;
			ref Vector3 reference = ref m_bulletStart[m_currentBulletIndex];
			reference = base.transform.position + base.transform.up * 0.15f;
			ref Vector3 reference2 = ref m_bulletTargets[m_currentBulletIndex];
			reference2 = base.transform.position + base.transform.up * 0.15f + base.transform.forward * 10f;
			if (m_darkBubsyBarn != null)
			{
				ref Vector3 reference3 = ref m_bulletTargets[m_currentBulletIndex];
				reference3 = m_darkBubsyBarn.FindTarget(base.transform.position, m_bulletTargets[m_currentBulletIndex], 1f);
			}
			m_currentBulletIndex = (int)Mathf.Repeat(m_currentBulletIndex + 1, m_bullets.Length);
			m_audioSource.PlayOneShot(shotSounds[UnityEngine.Random.Range(0, shotSounds.Length)]);
			if (shake)
			{
				UnityEngine.Object.FindObjectOfType<CamCam>().Shake(22.5f, 0.05f);
			}
		}
		for (int i = 0; i < m_bullets.Length; i++)
		{
			if (m_bulletTimes[i] >= 0f)
			{
				m_bullets[i].transform.position = Vector3.Lerp(m_bulletStart[i], m_bulletTargets[i], Mathf.Clamp01(m_bulletTimes[i] * 10f));
				m_bullets[i].transform.rotation = Quaternion.LookRotation(Vector3.Normalize(m_bulletTargets[i] - m_bulletStart[i]));
				m_bulletTimes[i] += Time.deltaTime;
				if (m_bulletTimes[i] > 0.1f)
				{
					m_bulletTimes[i] = -1f - Time.deltaTime;
				}
			}
			else
			{
				m_bullets[i].transform.position = Vector3.down * 100f;
			}
		}
		for (int j = 0; j < renderers.Length; j++)
		{
			renderers[j].enabled = !dontShoot;
		}
	}
}
