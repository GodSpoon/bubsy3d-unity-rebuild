using UnityEngine;
using UnityEngine.SceneManagement;
public class Coffin : MonoBehaviour
{
	public float xRot = 20f;

	public float yRot;

	public float spdLerp = 10f;

	public float forceMul = 100f;

	public float accelMul = 0.5f;

	public bool canInput;

	public float inputDelay = 1f;

	public float camDist = 10f;

	public Transform trail;

	private void Awake()
	{
		Invoke("EnableInput", inputDelay);
		if (!trail)
		{
			trail = base.transform.Find("Trail");
		}
		if (!(SceneManager.GetActiveScene().name != "hell") || base.gameObject.name.Contains("_dont_copy"))
		{
			return;
		}
		for (int i = 0; i < VarShare.multiBubs; i++)
		{
			string text = base.gameObject.name;
			base.gameObject.name += "_dont_copy";
			GameObject gameObject = UnityEngine.Object.Instantiate(base.gameObject);
			Vector3 position = Vector3.up * 15f;
			position += UnityEngine.Random.onUnitSphere * 12f;
			position += base.transform.position;
			gameObject.transform.position = position;
			AudioListener componentInChildren = GetComponentInChildren<AudioListener>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = false;
			}
			base.gameObject.name = text;
		}
	}

	private void EnableInput()
	{
		GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
		canInput = true;
	}

	private void Update()
	{
		if (!canInput)
		{
			return;
		}
		Vector2 vector = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
		Transform transform = Camera.main.transform;
		base.transform.Rotate(Vector3.up * vector.x * xRot * Time.deltaTime);
		Vector3 vector2 = transform.right * vector.x * 2f;
		vector2 += transform.forward * vector.y * accelMul;
		GetComponent<Rigidbody>().AddForce(vector2 * forceMul * Time.deltaTime);
		bool flag = Physics.Raycast(base.transform.position, -Vector3.up, 3.1f);
		Debug.DrawRay(base.transform.position, -base.transform.up);
		if (flag)
		{
			if (!GetComponent<AudioSource>().isPlaying)
			{
				GetComponent<AudioSource>().Play();
			}
		}
		else
		{
			GetComponent<AudioSource>().Stop();
		}
	}

	private void LateUpdate()
	{
		Transform transform = Camera.main.transform;
		Vector3 vector = transform.position - base.transform.position;
		if (vector.magnitude > camDist)
		{
			transform.transform.position = base.transform.position + vector.normalized * camDist;
		}
		transform.LookAt(base.transform.position);
		Vector3 eulerAngles = transform.eulerAngles;
		eulerAngles.z = 0f;
		transform.eulerAngles = eulerAngles;
		trail.position = base.transform.position + Vector3.down * 0.6f;
	}
}
