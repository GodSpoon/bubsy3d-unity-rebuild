using UnityEngine;
public class SmoothFollow : MonoBehaviour
{
	public Transform target;

	public float distance;

	public float height;

	public float heightDamping;

	public float rotationDamping;

	public float posDamp;

	public float rampUp;

	public SmoothFollow()
	{
		distance = 10f;
		height = 5f;
		heightDamping = 2f;
		rotationDamping = 3f;
		posDamp = 3f;
	}

	public virtual void LateUpdate()
	{
		if ((bool)target)
		{
			float y = target.eulerAngles.y;
			float b = target.position.y + height;
			float y2 = transform.eulerAngles.y;
			float y3 = transform.position.y;
			y2 = Mathf.LerpAngle(y2, y, rotationDamping * Time.deltaTime);
			y3 = Mathf.Lerp(y3, b, heightDamping * Time.deltaTime);
			Quaternion quaternion = Quaternion.Euler(0f, y2, 0f);
			Vector3 position = target.position;
			position -= quaternion * Vector3.forward * distance;
			position.y = y3;
			transform.position = Vector3.Lerp(transform.position, position, Time.deltaTime * posDamp * rampUp);
			transform.LookAt(target);
			rampUp = Mathf.Min(rampUp + Time.deltaTime, 1f);
		}
	}

	public virtual void Main()
	{
	}
}
