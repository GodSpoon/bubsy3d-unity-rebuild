using UnityEngine;
public class EnableByMode : MonoBehaviour
{
	public BubsyMode mode;

	public bool onGameObject = true;

	public MonoBehaviour[] onComponents;

	private void Awake()
	{
		OnTrigger(VarShare.currentMode == mode);
	}

	private void OnTrigger(bool active)
	{
		if (onGameObject)
		{
			base.gameObject.SetActive(active);
		}
		MonoBehaviour[] array = onComponents;
		foreach (MonoBehaviour monoBehaviour in array)
		{
			monoBehaviour.enabled = active;
		}
	}
}
