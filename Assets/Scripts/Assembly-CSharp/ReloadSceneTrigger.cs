using UnityEngine;
public class ReloadSceneTrigger : MonoBehaviour
{
	private void Start()
	{
		if (!base.name.StartsWith("Sword"))
		{
			GetComponent<Renderer>().enabled = false;
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.CompareTag("Player"))
		{
			Respawn(c.transform);
		}
	}

	private void Respawn(Transform other)
	{
		SpawnPoint.MoveToSpawn(other);
	}
}
