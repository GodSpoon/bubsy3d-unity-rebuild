using UnityEngine;
public class SmoothLookAtJS : MonoBehaviour
{
	public Transform target;

	public float damping;

	public bool smooth;

	public SmoothLookAtJS()
	{
		damping = 6f;
		smooth = true;
	}

	public virtual void LateUpdate()
	{
		if ((bool)target)
		{
			if (smooth)
			{
				Quaternion b = Quaternion.LookRotation(target.position - transform.position);
				transform.rotation = Quaternion.Slerp(transform.rotation, b, Time.deltaTime * damping);
			}
			else
			{
				transform.LookAt(target);
			}
		}
	}

	public virtual void Start()
	{
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().freezeRotation = true;
		}
	}

	public virtual void Main()
	{
	}
}
