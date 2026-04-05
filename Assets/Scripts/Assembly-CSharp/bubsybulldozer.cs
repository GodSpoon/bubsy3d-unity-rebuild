using UnityEngine;
public class bubsybulldozer : MonoBehaviour
{
	public Transform bubs;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		base.transform.position = bubs.position;
	}
}
