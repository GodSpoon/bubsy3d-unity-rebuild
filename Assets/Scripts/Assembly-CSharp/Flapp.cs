using UnityEngine;
public class Flapp : MonoBehaviour
{
	public float flapForce;

	public Vector3 flapVec;

	public bool grounded;

	public float rotateSpeed = 180f;

	public float maxSpeed = 20f;

	private void OnEnable()
	{
		VarShare.animName = "Glide";
	}

	private void Start()
	{
		if (VarShare.currentMode == BubsyMode.ghost && VarShare.ghostDadMode)
		{
			Vector3 localScale = base.transform.localScale;
			float num = 0.2f;
			float num2 = PlayerPrefs.GetInt("ghostLevel", 0);
			if (num2 > 0f)
			{
				num += Mathf.Sqrt(num2) * 0.1f;
			}
			localScale *= num;
			base.transform.localScale = localScale;
		}
	}

	private void Update()
	{
		grounded = Physics.Raycast(base.transform.position + Vector3.up * 1f, Vector3.down, 100f);
		Vector2 vec = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
		base.transform.Rotate(Vector3.up, vec.x * Time.deltaTime * rotateSpeed);
		if (grounded)
		{
			GetComponent<Rigidbody>().velocity = Vector3.MoveTowards(GetComponent<Rigidbody>().velocity, base.transform.forward * 1f * vec.y, Time.deltaTime * 4f);
		}
		if (Input.GetButtonDown("Jump"))
		{
			Flap(vec);
			VarShare.animName = "Glide";
		}
	}

	private void Flap(Vector2 vec)
	{
		Vector3 vector = flapVec;
		vector.z += vec.y;
		GetComponent<Rigidbody>().AddRelativeForce(vector * flapForce);
		float magnitude = GetComponent<Rigidbody>().velocity.magnitude;
		GetComponent<Rigidbody>().velocity = Vector3.ClampMagnitude(GetComponent<Rigidbody>().velocity, maxSpeed);
	}
}
