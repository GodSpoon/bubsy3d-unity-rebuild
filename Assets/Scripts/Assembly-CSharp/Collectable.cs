using UnityEngine;
public class Collectable : MonoBehaviour
{
	public AudioClip collectSound;

	private void Awake()
	{
		if (VarShare.weightyPickups)
		{
			base.gameObject.AddComponent<Rigidbody>();
			SphereCollider sphereCollider = base.gameObject.AddComponent<SphereCollider>();
			sphereCollider.radius = 0.2f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.name.StartsWith("bubsy"))
		{
			return;
		}
		if (VarShare.weightyPickups)
		{
			Vector3 normalized = (base.transform.position - other.transform.position).normalized;
			Vector3 vector = normalized + Vector3.up;
			GetComponent<Rigidbody>().AddForce(vector * 8f, ForceMode.Impulse);
			GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.onUnitSphere);
			AudioClip audioClip = collectSound;
			if (audioClip != null)
			{
				AudioSource.PlayClipAtPoint(audioClip, base.transform.position);
			}
		}
		else
		{
			OnCollect();
		}
	}

	private void OnCollect()
	{
		base.gameObject.SetActive(value: false);
		if ((bool)collectSound)
		{
			AudioSource.PlayClipAtPoint(collectSound, base.transform.position);
		}
		CollectionUI.OnCollect(base.gameObject.name);
	}

	private void Update()
	{
		base.transform.Rotate(0f, 1f, 0f);
	}
}
