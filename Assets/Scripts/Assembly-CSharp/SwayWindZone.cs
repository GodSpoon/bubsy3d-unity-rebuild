using UnityEngine;
using System;
using UnityEngine.Events;

public class SwayWindZone : MonoBehaviour
{
	[Serializable]
	public class SwayMessageEvent : UnityEvent<string, string, string>
	{
	}

	public SwayMessageEvent SwayEvent;

	public void ApplySwaying(Coconut.SwayControl[] swayControllers)
	{
		string swayMessage = GetSwayMessage(swayControllers[0]);
		string swayMessage2 = GetSwayMessage(swayControllers[1]);
		string swayMessage3 = GetSwayMessage(swayControllers[2]);
		SwayEvent.Invoke(swayMessage, swayMessage2, swayMessage3);
	}

	private string GetSwayMessage(Coconut.SwayControl sw)
	{
		string text = string.Empty;
		Coconut.SwayType[] swayTypes = sw.swayTypes;
		foreach (Coconut.SwayType swayType in swayTypes)
		{
			text += (char)swayType;
		}
		return text;
	}
}
