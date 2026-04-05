using UnityEngine;
public class SpringFollowCamera : MonoBehaviour
{
	public Transform target;

	public float distance;

	public float height;

	public float smoothLag;

	public float maxSpeed;

	public float snapLag;

	public float clampHeadPositionScreenSpace;

	public LayerMask lineOfSightMask;

	private bool isSnapping;

	private Vector3 headOffset;

	private Vector3 centerOffset;

	private ThirdPersonController controller;

	private Vector3 velocity;

	private float targetHeight;

	public SpringFollowCamera()
	{
		distance = 4f;
		height = 1f;
		smoothLag = 0.2f;
		maxSpeed = 10f;
		snapLag = 0.3f;
		clampHeadPositionScreenSpace = 0.75f;
		headOffset = Vector3.zero;
		centerOffset = Vector3.zero;
		velocity = Vector3.zero;
		targetHeight = 100000f;
	}

	public virtual void Awake()
	{
		CharacterController characterController = (CharacterController)target.GetComponent<Collider>();
		if ((bool)characterController)
		{
			centerOffset = characterController.bounds.center - target.position;
			headOffset = centerOffset;
			headOffset.y = characterController.bounds.max.y - target.position.y;
		}
		if ((bool)target)
		{
			controller = (ThirdPersonController)target.GetComponent(typeof(ThirdPersonController));
		}
		if (!controller)
		{
			Debug.Log("Please assign a target to the camera that has a Third Person Controller script component.");
		}
	}

	public virtual void LateUpdate()
	{
		Vector3 vector = target.position + centerOffset;
		Vector3 headPos = target.position + headOffset;
		if (controller.IsJumping())
		{
			float num = vector.y + height;
			if (num < targetHeight || !(num - targetHeight <= 5f))
			{
				targetHeight = vector.y + height;
			}
		}
		else
		{
			targetHeight = vector.y + height;
		}
		if (isSnapping)
		{
			ApplySnapping(vector);
		}
		else
		{
			ApplyPositionDamping(new Vector3(vector.x, targetHeight, vector.z));
		}
		SetUpRotation(vector, headPos);
	}

	public virtual void ApplySnapping(Vector3 targetCenter)
	{
		Vector3 position = transform.position;
		Vector3 vector = position - targetCenter;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		float y = target.eulerAngles.y;
		float y2 = transform.eulerAngles.y;
		y2 = Mathf.SmoothDampAngle(y2, y, ref velocity.x, snapLag);
		magnitude = Mathf.SmoothDamp(magnitude, distance, ref velocity.z, snapLag);
		Vector3 newPosition = targetCenter;
		newPosition += Quaternion.Euler(0f, y2, 0f) * Vector3.back * magnitude;
		newPosition.y = Mathf.SmoothDamp(position.y, targetCenter.y + height, ref velocity.y, smoothLag, maxSpeed);
		newPosition = AdjustLineOfSight(newPosition, targetCenter);
		transform.position = newPosition;
		if (!(AngleDistance(y2, y) >= 3f))
		{
			isSnapping = false;
			velocity = Vector3.zero;
		}
	}

	public virtual Vector3 AdjustLineOfSight(Vector3 newPosition, Vector3 target)
	{
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 result;
		if (Physics.Linecast(target, newPosition, out hitInfo, lineOfSightMask.value))
		{
			velocity = Vector3.zero;
			result = hitInfo.point;
		}
		else
		{
			result = newPosition;
		}
		return result;
	}

	public virtual void ApplyPositionDamping(Vector3 targetCenter)
	{
		Vector3 position = transform.position;
		Vector3 vector = position - targetCenter;
		vector.y = 0f;
		Vector3 vector2 = vector.normalized * distance + targetCenter;
		Vector3 position2 = AdjustLineOfSight(new Vector3
		{
			x = Mathf.SmoothDamp(position.x, vector2.x, ref velocity.x, smoothLag, maxSpeed),
			z = Mathf.SmoothDamp(position.z, vector2.z, ref velocity.z, smoothLag, maxSpeed),
			y = Mathf.SmoothDamp(position.y, targetCenter.y, ref velocity.y, smoothLag, maxSpeed)
		}, targetCenter);
		transform.position = position2;
	}

	public virtual void SetUpRotation(Vector3 centerPos, Vector3 headPos)
	{
		Vector3 position = transform.position;
		Vector3 vector = centerPos - position;
		Quaternion quaternion = Quaternion.LookRotation(new Vector3(vector.x, 0f, vector.z));
		Vector3 forward = Vector3.forward * distance + Vector3.down * height;
		transform.rotation = quaternion * Quaternion.LookRotation(forward);
		Ray ray = GetComponent<Camera>().ViewportPointToRay(new Vector3(0.5f, 0.5f, 1f));
		Ray ray2 = GetComponent<Camera>().ViewportPointToRay(new Vector3(0.5f, clampHeadPositionScreenSpace, 1f));
		Vector3 point = ray.GetPoint(distance);
		Vector3 point2 = ray2.GetPoint(distance);
		float num = Vector3.Angle(ray.direction, ray2.direction);
		float num2 = num / (point.y - point2.y);
		float num3 = num2 * (point.y - centerPos.y);
		if (!(num3 >= num))
		{
			num3 = 0f;
			return;
		}
		num3 -= num;
		transform.rotation *= Quaternion.Euler(0f - num3, 0f, 0f);
	}

	public virtual float AngleDistance(float a, float b)
	{
		a = Mathf.Repeat(a, 360f);
		b = Mathf.Repeat(b, 360f);
		return Mathf.Abs(b - a);
	}

	public virtual void Main()
	{
	}
}
