using UnityEngine;
public class OrbitCamera : MonoBehaviour
{
	public Transform target;

	public Vector3 targetOffset;

	public float distance;

	public LayerMask lineOfSightMask;

	public float closerRadius;

	public float closerSnapLag;

	public float xSpeed;

	public float ySpeed;

	public int yMinLimit;

	public int yMaxLimit;

	private float currentDistance;

	private float x;

	private float y;

	private float distanceVelocity;

	public OrbitCamera()
	{
		targetOffset = Vector3.zero;
		distance = 4f;
		closerRadius = 0.2f;
		closerSnapLag = 0.2f;
		xSpeed = 200f;
		ySpeed = 80f;
		yMinLimit = -20;
		yMaxLimit = 80;
		currentDistance = 10f;
	}

	public virtual void Start()
	{
		Vector3 eulerAngles = transform.eulerAngles;
		x = eulerAngles.y;
		y = eulerAngles.x;
		currentDistance = distance;
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().freezeRotation = true;
		}
	}

	public virtual void LateUpdate()
	{
		if ((bool)target)
		{
			x += Input.GetAxis("Mouse X") * xSpeed * 0.02f;
			y -= Input.GetAxis("Mouse Y") * ySpeed * 0.02f;
			y = ClampAngle(y, yMinLimit, yMaxLimit);
			Quaternion quaternion = Quaternion.Euler(y, x, 0f);
			Vector3 vector = target.position + targetOffset;
			Vector3 vector2 = quaternion * -Vector3.forward;
			float num = AdjustLineOfSight(vector, vector2);
			currentDistance = Mathf.SmoothDamp(currentDistance, num, ref distanceVelocity, closerSnapLag * 0.3f);
			transform.rotation = quaternion;
			transform.position = vector + vector2 * currentDistance;
		}
	}

	public virtual float AdjustLineOfSight(Vector3 target, Vector3 direction)
	{
		RaycastHit hitInfo = default(RaycastHit);
		return (!Physics.Raycast(target, direction, out hitInfo, distance, lineOfSightMask.value)) ? distance : (hitInfo.distance - closerRadius);
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (!(angle >= -360f))
		{
			angle += 360f;
		}
		if (!(angle <= 360f))
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	public virtual void Main()
	{
	}
}
