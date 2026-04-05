using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class PalmTree : MonoBehaviour
{
	[Serializable]
	public class SwayEvent : UnityEvent<List<List<Coconut.SwayControl>>>
	{
	}

	[Serializable]
	public class SwayBranch
	{
		public Coconut[] Coconuts;
	}

	public bool SwayOnAwake;

	public Coconut.WeatherType CurrentWeather;

	public SwayBranch[] Branches;

	public SwayEvent TreeSwayed;

	private void Awake()
	{
		if (SwayOnAwake)
		{
			StartSway();
		}
	}

	public void ApplyCurrentWeather()
	{
		SwayBranch[] branches = Branches;
		foreach (SwayBranch swayBranch in branches)
		{
			Coconut[] coconuts = swayBranch.Coconuts;
			foreach (Coconut coconut in coconuts)
			{
				coconut.ApplyWeather(CurrentWeather);
			}
		}
	}

	public List<List<Coconut.SwayControl>> StartSway()
	{
		List<List<Coconut.SwayControl>> list = new List<List<Coconut.SwayControl>>();
		for (int i = 0; i < Branches.Length; i++)
		{
			List<Coconut.SwayControl> list2 = new List<Coconut.SwayControl>(Branches[i].Coconuts.Length);
			list.Add(list2);
			for (int j = 0; j < Branches[i].Coconuts.Length; j++)
			{
				Coconut coconut = Branches[i].Coconuts[j];
				coconut.CalculateBoundsAndSwaying();
				list2.Add(coconut.swayControl);
			}
		}
		TreeSwayed.Invoke(list);
		return list;
	}
}
