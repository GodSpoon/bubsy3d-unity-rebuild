using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class GraveFallTrigger : MonoBehaviour
{
	public bool oneTime = true;

	public Transform Grave;

	public AnimationCurve Curve;

	public float Length = 1.5f;

	public float Delay;

	public Vector3 EndEuler = Vector3.right * 90f;

	public AudioClip FallSound;

	public UnityEvent TriggerOnEnd;

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("bubsy"))
		{
			Trigger();
		}
	}

	public void Trigger()
	{
		StartCoroutine(Co_AnimateFall());
		AudioSource.PlayClipAtPoint(FallSound, base.transform.position);
		if (oneTime)
		{
			GetComponent<Collider>().enabled = false;
			base.enabled = false;
		}
	}

	private IEnumerator Co_AnimateFall()
	{
		if (Delay > 0f)
		{
			yield return new WaitForSeconds(Delay);
		}
		float t = 0f;
		Vector3 startRot = Grave.transform.localEulerAngles;
		Vector3 endRot = EndEuler;
		for (; t < Length; t += Time.deltaTime)
		{
			float rel = Curve.Evaluate(t / Length);
			Grave.transform.localEulerAngles = Vector3.SlerpUnclamped(startRot, endRot, rel);
			yield return null;
		}
		Grave.transform.localEulerAngles = endRot;
		TriggerOnEnd.Invoke();
	}
}
