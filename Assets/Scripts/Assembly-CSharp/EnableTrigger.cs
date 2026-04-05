using UnityEngine;
using System.Collections.Generic;
public class EnableTrigger : MonoBehaviour
{
	public bool oneTime = true;

	public List<GameObject> enableList;

	public List<GameObject> disableList;

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("bubsy"))
		{
			Trigger();
		}
	}

	public void Trigger()
	{
		foreach (GameObject enable in enableList)
		{
			enable.SetActive(value: true);
		}
		foreach (GameObject disable in disableList)
		{
			disable.SetActive(value: false);
		}
		if (oneTime)
		{
			GetComponent<Collider>().enabled = false;
			base.enabled = false;
		}
	}
}
