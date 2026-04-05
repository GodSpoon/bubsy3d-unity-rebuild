using UnityEngine;
using System.Collections;
public class SpawnPoint : MonoBehaviour
{
	public static SpawnPoint currentSpawn;

	public bool autoEnable;

	public static void MoveToSpawn(Transform trans)
	{
		if ((bool)currentSpawn)
		{
			currentSpawn.Spawn(trans);
		}
	}

	private void Awake()
	{
		if (autoEnable)
		{
			Trigger();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Trigger();
		}
	}

	public void Trigger()
	{
		currentSpawn = this;
	}

	public void Spawn(Transform trans)
	{
		StartCoroutine(Co_Spawn(trans));
	}

	private IEnumerator Co_Spawn(Transform trans)
	{
		MonoBehaviour.print(CollectionUI.instance);
		MonoBehaviour.print(CollectionUI.instance.deathPrefab);
		MonoBehaviour.print(trans);
		GameObject gobj = UnityEngine.Object.Instantiate(CollectionUI.instance.deathPrefab, trans.position, CollectionUI.instance.deathPrefab.transform.rotation);
		UnityEngine.Object.Destroy(gobj.gameObject, 5f);
		gobj.transform.parent = trans;
		gobj.transform.LookAt(Camera.main.transform);
		trans.SendMessage("HidePlayer", SendMessageOptions.DontRequireReceiver);
		yield return new WaitForSeconds(1.5f);
		if (VarShare.roguelikeMode)
		{
			Application.Quit();
		}
		gobj.transform.parent = null;
		trans.position = base.transform.position;
		trans.rotation = base.transform.rotation;
		yield return new WaitForSeconds(0.25f);
		gobj = UnityEngine.Object.Instantiate(CollectionUI.instance.spawnPrefab, trans.position + Vector3.up, CollectionUI.instance.spawnPrefab.transform.rotation);
		yield return new WaitForSeconds(1.5f);
		trans.SendMessage("ShowPlayer", SendMessageOptions.DontRequireReceiver);
	}
}
