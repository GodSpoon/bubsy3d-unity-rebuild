using UnityEngine;
using UnityEngine.SceneManagement;
public class beesCam : MonoBehaviour
{
	public Transform bubs;

	public Transform keyFrame;

	private float offset = -19f;

	public bool locked = true;

	public float freezeTime = 3f;

	private float freeze;

	public Transform artMesh;

	public Transform eyeMesh;

	private Rigidbody[] GOS;

	public Transform flicka;

	private bool countingdownending;

	private float endingCountDown;

	private bool fadeOut;

	private float flickerTime;

	private void Awake()
	{
		if (VarShare.gunMode)
		{
			GetComponent<CamCam>().target = bubs;
			GetComponent<CamCam>().enabled = true;
		}
	}

	private void Start()
	{
		GOS = UnityEngine.Object.FindObjectsOfType(typeof(Rigidbody)) as Rigidbody[];
	}

	private void Update()
	{
		if (Vector3.Distance(bubs.position, artMesh.position) < 8f || Input.GetKeyDown(KeyCode.N))
		{
			countingdownending = true;
		}
		if (countingdownending && !fadeOut)
		{
			endingCountDown += Time.deltaTime;
			if (endingCountDown > 20f)
			{
				Rigidbody[] gOS = GOS;
				foreach (Rigidbody rigidbody in gOS)
				{
					rigidbody.AddExplosionForce(15f, artMesh.position + artMesh.right * -4.1f, 10f, 1f, ForceMode.VelocityChange);
					fadeOut = true;
					freeze = 0f;
				}
			}
		}
		float num = UnityEngine.Random.Range(0.99f, 1.01f);
		artMesh.localScale = Vector3.one * num;
		artMesh.GetComponent<Renderer>().material.SetColor("_Color", new Color(UnityEngine.Random.Range(0.6f, 1f), UnityEngine.Random.Range(0.6f, 1f), UnityEngine.Random.Range(0.4f, 1f)));
		eyeMesh.GetComponent<Renderer>().material.SetColor("_Color", new Color(UnityEngine.Random.Range(0.6f, 1f), UnityEngine.Random.Range(0.6f, 1f), UnityEngine.Random.Range(0.4f, 1f)));
	}

	private void LateUpdate()
	{
		if (!fadeOut && !VarShare.gunMode)
		{
			freeze += Time.deltaTime;
			if (freeze > freezeTime)
			{
				if (freeze <= freezeTime + 1.5f)
				{
					base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(bubs.position + bubs.forward * 10f - base.transform.position, Vector3.up), Time.deltaTime * 2f);
				}
				else if (freeze > freezeTime + 1.5f)
				{
					base.transform.rotation = Quaternion.Slerp(base.transform.rotation, keyFrame.rotation, Time.deltaTime * 1f);
				}
				float num = ((!(freeze <= freezeTime + 1.5f)) ? 2f : 0.5f);
				base.transform.position = new Vector3(Mathf.Lerp(base.transform.position.x, Mathf.Clamp(bubs.position.x - offset, -1.467651f, 10000f), Time.deltaTime * num * 2f), Mathf.Lerp(base.transform.position.y, keyFrame.position.y, Time.deltaTime * num), Mathf.Lerp(base.transform.position.z, keyFrame.position.z, Time.deltaTime * num));
			}
			return;
		}
		bool flag = false;
		if (VarShare.gunMode)
		{
			flag = true;
		}
		float num2 = Vector3.Distance(Vector3.up * 2.5f + artMesh.position + artMesh.right * -4.1f, base.transform.position);
		if ((!VarShare.gunMode) ? (num2 < 11.9f) : (num2 < 1.2f))
		{
			if (num2 < 1.2f)
			{
				flicka.GetComponent<Camera>().enabled = true;
				flag = true;
				SceneManager.LoadScene("credits");
			}
			else
			{
				flickerTime += Time.deltaTime;
				if (flickerTime > 0.05f)
				{
					flicka.GetComponent<Camera>().enabled = !flicka.GetComponent<Camera>().enabled;
					flickerTime = 0f;
				}
			}
		}
		if (!flag)
		{
			Vector3 forward = Vector3.up * 2.5f + artMesh.position + artMesh.right * -4.1f - base.transform.position;
			freeze += Time.deltaTime;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(forward, Vector3.up), Time.deltaTime);
			base.transform.position += forward.normalized * Time.deltaTime * 4f;
		}
	}
}
