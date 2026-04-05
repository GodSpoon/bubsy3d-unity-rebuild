using UnityEngine;
using System.Collections;
public class CoffCam : MonoBehaviour
{
	public Transform target;

	private float vel;

	private float rotvel;

	private float max;

	private void Awake()
	{
		if (VarShare.currentMode == BubsyMode.bubsy)
		{
			StartCoroutine(Co_Move());
			StartCoroutine(Co_Rot());
		}
	}

	private IEnumerator Co_Rot()
	{
		yield return new WaitForSeconds(3f);
		while (true)
		{
			Vector3 eul = base.transform.eulerAngles;
			Vector3 targetPos = target.position + ((!target.GetComponent<Rigidbody>()) ? (Vector3.down * 0.5f) : (target.GetComponent<Rigidbody>().velocity / 10f));
			base.transform.LookAt(targetPos, Vector3.up);
			eul.x = Mathf.SmoothDampAngle(eul.x, base.transform.eulerAngles.x, ref rotvel, Time.deltaTime * 2f, max);
			base.transform.eulerAngles = eul;
			max += Time.deltaTime * 15f;
			yield return null;
		}
	}

	private IEnumerator Co_Move()
	{
		float gy = 8f;
		yield return new WaitForSeconds(1f);
		while (base.transform.position.y < gy)
		{
			Vector3 tv = base.transform.position;
			tv.y = Mathf.SmoothDamp(base.transform.position.y, gy, ref vel, Time.deltaTime * 200f, 3f);
			base.transform.position = tv;
			yield return null;
		}
		vel = 0f;
	}
}
