using UnityEngine;
using System.Collections;
public class DarkBubsy : MonoBehaviour
{
	private bool m_dieing;

	public DarkBubsyBarn barn;

	public WeaponManager weap;

	public float speed = 2f;

	private bool m_hasPlayedDeathCry;

	public AudioSource source;

	private float startHeight;

	private void Start()
	{
		base.transform.GetChild(0).GetComponent<Animation>().wrapMode = WrapMode.Loop;
		startHeight = base.transform.position.y;
	}

	private void Update()
	{
		if (m_dieing && !m_hasPlayedDeathCry)
		{
			m_hasPlayedDeathCry = true;
			source.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
			source.Play();
		}
		if (!m_dieing)
		{
			Vector3 normalized = (barn.enemy.position + Vector3.up * 0.4f - base.transform.position).normalized;
			base.transform.position += normalized * speed * Time.deltaTime;
			Vector3 position = base.transform.position;
			position[1] = Mathf.Clamp(position[1], -1000f, startHeight + 0.4f);
			base.transform.position = position;
			base.transform.rotation = Quaternion.LookRotation(normalized);
		}
	}

	public void Hit(Vector3 boomPosition, float boomRadius, float boomForce)
	{
		GetComponent<Rigidbody>().isKinematic = false;
		GetComponent<Rigidbody>().AddExplosionForce(boomForce, boomPosition, boomRadius, 2.3f, ForceMode.VelocityChange);
		GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.onUnitSphere * 32f, ForceMode.VelocityChange);
		StartCoroutine(Die(1));
	}

	private IEnumerator Die(int killType)
	{
		weap.MarkKill(killType);
		base.transform.GetChild(0).GetComponent<Animation>().CrossFade("jump", 0.1f);
		m_dieing = true;
		barn.Remove(this);
		yield return new WaitForSeconds(1f);
		Renderer render = base.transform.GetChild(0).GetChild(0).GetComponent<Renderer>();
		float t = 0f;
		while (t < 2f)
		{
			t += 0.1f;
			render.enabled = !render.enabled;
			yield return new WaitForSeconds(0.1f);
		}
		base.gameObject.SetActive(value: false);
	}

	public void OnCollisionEnter(Collision other)
	{
		if (!m_dieing && other.gameObject.name == "BoomSword")
		{
			StartCoroutine(Die(0));
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (!m_dieing)
		{
			if (other.name == "BoomVolume(Clone)")
			{
				Hit(other.bounds.center, other.bounds.extents.magnitude * 2f, 11f);
			}
			else if (other.name == "BoomVolumeGun")
			{
				GetComponent<Rigidbody>().isKinematic = false;
				GetComponent<Rigidbody>().AddForce(other.transform.forward * 8f + Vector3.up * 2f, ForceMode.VelocityChange);
				GetComponent<Rigidbody>().AddTorque(Vector3.up * 11690f, ForceMode.VelocityChange);
				GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.onUnitSphere * 32f, ForceMode.VelocityChange);
				StartCoroutine(Die(0));
			}
			else if (other.name == "BoomSword")
			{
				GetComponent<Rigidbody>().isKinematic = false;
				GetComponent<Rigidbody>().AddForce(other.transform.right * -13f + Vector3.up * 1f, ForceMode.VelocityChange);
				GetComponent<Rigidbody>().AddTorque(Vector3.up * 11690f, ForceMode.VelocityChange);
				GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.onUnitSphere * 32f, ForceMode.VelocityChange);
				StartCoroutine(Die(0));
			}
		}
	}
}
