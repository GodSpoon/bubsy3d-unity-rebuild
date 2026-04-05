using UnityEngine;
public class MoveCapsule : MonoBehaviour
{
	private Rigidbody rb;

	private float addForce;

	private void Start()
	{
		addForce = 3f;
		rb = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (base.transform.position.x > 3f)
		{
			addForce = -3f;
		}
		if (base.transform.position.x < -3f)
		{
			addForce = 3f;
		}
		rb.AddForce(Vector3.right * addForce);
	}
}
