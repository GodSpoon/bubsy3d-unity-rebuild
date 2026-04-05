using UnityEngine;
using UnityEngine.Events;

public class UnityEventTrigger : MonoBehaviour
{
	public bool once = true;

	public UnityEvent onTriggerEvent;

	private void Start()
	{
		if ((bool)GetComponent<Renderer>())
		{
			GetComponent<Renderer>().enabled = false;
		}
		GetComponent<Collider>().isTrigger = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("bubsy"))
		{
			Trigger();
		}
	}

	public void Trigger()
	{
		onTriggerEvent.Invoke();
		if (once)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
