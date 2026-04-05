using UnityEngine;
using System.Collections;
public class SkeletonEnemy : MonoBehaviour
{
	public Transform target;

	public ParticleSystem particles;

	private void Start()
	{
		base.transform.Find("skeleton").gameObject.SetActive(value: false);
		base.transform.Find("Bip01").gameObject.SetActive(value: false);
		target = GameObject.FindGameObjectWithTag("Player").transform;
		Spawn(base.transform.position);
	}

	public void Spawn(Vector3 position)
	{
		StartCoroutine(Co_Spawn(position));
	}

	private IEnumerator Co_Spawn(Vector3 position)
	{
		particles.transform.parent = null;
		particles.transform.position = position + Vector3.down * 3f;
		yield return new WaitForSeconds(2f);
		base.transform.Find("skeleton").gameObject.SetActive(value: true);
		base.transform.Find("Bip01").gameObject.SetActive(value: true);
		float t = 0f;
		float dist = 4f;
		while (t < 4f)
		{
			Vector3 offset = Vector3.down * Mathf.Lerp(dist, 0f, t * 0.25f);
			base.transform.position = position + offset;
			t += Time.deltaTime;
			yield return null;
		}
		base.transform.position = position;
		particles.transform.parent = base.transform;
		particles.enableEmission = false;
	}
}
