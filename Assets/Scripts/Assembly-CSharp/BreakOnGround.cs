using UnityEngine;
public class BreakOnGround : MonoBehaviour
{
	public string breakerName;

	public bool anyCollision;

	public float destroyTimer = 1f;

	public float explodeForce = 500f;

	public AudioClip soundClip;

	private bool isEnabled = true;

	public CoffCam cam1;

	public MonoBehaviour cam2;

	public MonoBehaviour bubs;

	private void Start()
	{
		GetComponent<AudioSource>().Play();
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (isEnabled && (anyCollision || collision.collider.name == breakerName))
		{
			DoBreak();
		}
	}

	public void DoBreak()
	{
		GetComponent<AudioSource>().Stop();
		if ((bool)soundClip)
		{
			AudioSource.PlayClipAtPoint(soundClip, base.transform.position);
		}
		if ((bool)base.transform.parent)
		{
			base.transform.parent = null;
		}
		DoBreak(base.transform);
		isEnabled = false;
		GetComponent<Collider>().enabled = false;
		bubs.transform.position = base.transform.position;
		cam1.target = bubs.transform;
		bubs.SendMessage("ShowPlayer");
		Invoke("DoSwitch", 1f);
	}

	public void DoSwitch()
	{
		cam1.enabled = false;
		cam2.enabled = true;
		Camera.main.GetComponent<AudioSource>().Play();
		DialogBox dialogBox = DialogBox.Show("What a wild ride. Im finally an adult", 6f, bubs.transform);
		foreach (Transform item in dialogBox.gameObject.transform)
		{
			item.gameObject.layer = 12;
		}
	}

	public void DoBreak(Transform tran)
	{
		if (tran.name.StartsWith("bubsy"))
		{
			return;
		}
		foreach (Transform item in tran)
		{
			DoBreak(item);
		}
		tran.DetachChildren();
		if (!tran.GetComponent<Rigidbody>())
		{
			tran.gameObject.AddComponent<Rigidbody>();
		}
		tran.GetComponent<Rigidbody>().useGravity = true;
		tran.GetComponent<Rigidbody>().AddExplosionForce(explodeForce, base.transform.position + Vector3.up * 1.5f + UnityEngine.Random.insideUnitSphere * 0.5f, 10f, 3f);
		tran.GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.onUnitSphere * 100f);
		UnityEngine.Object.Destroy(tran.gameObject, destroyTimer);
	}
}
