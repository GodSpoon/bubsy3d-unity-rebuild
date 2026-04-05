using UnityEngine;
public class RPGGun : MonoBehaviour
{
	public Transform rocket;

	public float fireRate = 1f;

	public float missleTravelTime = 0.2f;

	public GameObject explosion;

	private CamCam m_camCam;

	private AudioSource m_audioSource;

	public ParticleSystem particles;

	public AudioClip launchSound;

	public AudioClip explosionSound;

	private bool m_missleTraveling;

	private float m_missleTime;

	private Vector3 m_missleTargetPos;

	private DarkBubsyBarn m_darkBubsyBarn;

	private Vector3 m_missleStartPos;

	public Transform rightArm;

	private WeaponManager weap;

	public bool dontShoot;

	public MeshRenderer[] renderers;

	private ToStoneCutscene m_cutScene;

	public bool overrideFire;

	private float m_fireTime;

	private void Start()
	{
		m_cutScene = UnityEngine.Object.FindObjectOfType<ToStoneCutscene>();
		m_audioSource = GetComponent<AudioSource>();
		m_darkBubsyBarn = UnityEngine.Object.FindObjectOfType<DarkBubsyBarn>();
		m_camCam = UnityEngine.Object.FindObjectOfType<CamCam>();
		rocket.parent = null;
		base.transform.parent = rightArm.GetChild(0).GetChild(0).GetChild(0);
		base.transform.localPosition = new Vector3(-0.26f, 0.389f, 0.091f);
		base.transform.localRotation = Quaternion.Euler(49f, 92.5f, 43.8f);
		base.transform.localScale = Vector3.one * 3.33f;
		weap = UnityEngine.Object.FindObjectOfType<WeaponManager>();
		if (weap == null)
		{
			weap = base.transform.parent.gameObject.AddComponent<WeaponManager>();
		}
		weap.rpg = this;
		dontShoot = true;
	}

	private void LateUpdate()
	{
		Quaternion quaternion = Quaternion.Euler(354f, 1.5f, 138.76f);
	}

	private void Update()
	{
		if (m_darkBubsyBarn == null)
		{
			m_darkBubsyBarn = UnityEngine.Object.FindObjectOfType<DarkBubsyBarn>();
		}
		m_fireTime += Time.deltaTime * (float)((!dontShoot) ? 1 : 0);
		if (dontShoot)
		{
			m_fireTime = fireRate - 0.1f;
		}
		if (m_fireTime > fireRate)
		{
			m_fireTime = 0f;
			m_missleTime = 0f;
			m_missleTraveling = true;
			m_missleTargetPos = base.transform.position + base.transform.forward * 10f;
			if (m_darkBubsyBarn != null)
			{
				m_missleTargetPos = m_darkBubsyBarn.FindTarget(base.transform.position, m_missleTargetPos, 4f);
			}
			m_missleStartPos = base.transform.position;
			m_cutScene.Shake(22.5f, 0.06f);
			m_audioSource.PlayOneShot(launchSound);
			particles.Play();
			weap.MarkKill(1);
		}
		if (m_missleTraveling)
		{
			m_missleTime += Time.deltaTime;
			rocket.position = Vector3.Lerp(m_missleStartPos, m_missleTargetPos, m_missleTime / missleTravelTime);
			rocket.rotation = Quaternion.LookRotation(m_missleTargetPos - m_missleStartPos);
			rocket.localRotation *= Quaternion.Euler(-90f, 0f, 0f);
			if (m_missleTime > missleTravelTime)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(explosion);
				gameObject.transform.position = m_missleTargetPos;
				m_cutScene.Shake(3.5f, 0.5f);
				gameObject.SetActive(value: true);
				m_missleTraveling = false;
				AudioSource.PlayClipAtPoint(explosionSound, m_camCam.transform.position);
			}
		}
		else
		{
			if (dontShoot)
			{
				rocket.position = Vector3.down * 100f;
			}
			else
			{
				rocket.position = base.transform.position;
			}
			rocket.rotation = base.transform.rotation * Quaternion.Euler(-90f, 0f, 0f);
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].enabled = !dontShoot;
		}
	}
}
