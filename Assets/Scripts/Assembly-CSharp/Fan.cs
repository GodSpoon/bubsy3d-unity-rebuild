using UnityEngine;
public class Fan : MonoBehaviour
{
	public Transform fanBlades;

	private void Start()
	{
		GetComponent<Renderer>().enabled = false;
	}

	private void Update()
	{
		fanBlades.Rotate(0f, 10f, 0f);
	}

	private void OnTriggerStay(Collider c)
	{
		if (c.CompareTag("Player"))
		{
			c.gameObject.BroadcastMessage("IsHittingFan", SendMessageOptions.DontRequireReceiver);
		}
	}
}
