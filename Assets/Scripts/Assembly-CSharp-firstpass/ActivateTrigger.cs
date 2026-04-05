using UnityEngine;
public class ActivateTrigger : MonoBehaviour
{
	public enum Mode
	{
		Trigger,
		Replace,
		Activate,
		Enable,
		Animate,
		Deactivate
	}

	public Mode action = Mode.Activate;

	public UnityEngine.Object target;

	public GameObject source;

	public int triggerCount = 1;

	public bool repeatTrigger;

	private void DoActivateTrigger()
	{
		triggerCount--;
		if (triggerCount != 0 && !repeatTrigger)
		{
			return;
		}
		UnityEngine.Object obj = ((!(target != null)) ? base.gameObject : target);
		Behaviour behaviour = obj as Behaviour;
		GameObject gameObject = obj as GameObject;
		if (behaviour != null)
		{
			gameObject = behaviour.gameObject;
		}
		switch (action)
		{
		case Mode.Trigger:
			gameObject.BroadcastMessage("DoActivateTrigger");
			break;
		case Mode.Replace:
			if (source != null)
			{
				UnityEngine.Object.Instantiate(source, gameObject.transform.position, gameObject.transform.rotation);
				UnityEngine.Object.DestroyObject(gameObject);
			}
			break;
		case Mode.Activate:
			gameObject.SetActive(true);
			break;
		case Mode.Enable:
			if (behaviour != null)
			{
				behaviour.enabled = true;
			}
			break;
		case Mode.Animate:
			gameObject.GetComponent<Animation>().Play();
			break;
		case Mode.Deactivate:
			gameObject.SetActive(false);
			break;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		DoActivateTrigger();
	}
}
