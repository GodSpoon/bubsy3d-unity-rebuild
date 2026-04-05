using UnityEngine;
using System;

public class Coconut : MonoBehaviour
{
	public class SwayControl
	{
		[HideInInspector]
		public SwayType[] swayTypes;

		public SwayControl parentSway;

		public void ApplyWeather(WeatherType weather)
		{
			for (int i = 0; i < swayTypes.Length; i++)
			{
				swayTypes[i] = (SwayType)((int)swayTypes[i] | (int)weather);
			}
		}
	}

	[Flags]
	public enum SwayType
	{
		None = 0,
		East = 1,
		West = 2,
		North = 4,
		South = 8,
		Up = 0x10,
		Down = 0x20,
		Weak = 0x40,
		Strong = 0x80
	}

	[Flags]
	public enum WeatherType
	{
		None = 0,
		Breeze = 1,
		Wind = 2,
		Storm = 4,
		Rain = 8,
		Snow = 0x10,
		Hail = 0x20
	}

	public Bounds bounds;

	public SwayControl swayControl;

	public void Awake()
	{
		swayControl = new SwayControl();
	}

	public void ApplyWeather(WeatherType weather)
	{
		if (swayControl == null)
		{
			swayControl = new SwayControl();
		}
		swayControl.ApplyWeather(weather);
	}

	public void CalculateBoundsAndSwaying()
	{
		if (swayControl == null)
		{
			swayControl = new SwayControl();
		}
		Mesh sharedMesh = GetComponent<MeshFilter>().sharedMesh;
		bounds = default(Bounds);
		swayControl.swayTypes = new SwayType[sharedMesh.vertexCount];
		for (int i = 0; i < sharedMesh.vertexCount; i++)
		{
			bounds.Encapsulate(sharedMesh.vertices[i]);
			Vector2 vector = sharedMesh.uv[i];
			Vector2 vector2 = sharedMesh.uv2[i];
			Color color = sharedMesh.colors[i];
			SwayType swayType = SwayType.None;
			if (vector.x >= 0.5f)
			{
				swayType |= SwayType.East;
			}
			if (vector.y >= 0.5f)
			{
				swayType |= SwayType.West;
			}
			if (vector2.x >= 0.5f)
			{
				swayType |= SwayType.North;
			}
			if (vector2.y >= 0.5f)
			{
				swayType |= SwayType.South;
			}
			if (color.r >= 0.5f)
			{
				swayType |= SwayType.Up;
			}
			if (color.g >= 0.5f)
			{
				swayType |= SwayType.Down;
			}
			if (color.b >= 0.5f)
			{
				swayType |= SwayType.Weak;
			}
			if (color.a >= 0.5f)
			{
				swayType |= SwayType.Strong;
			}
			swayControl.swayTypes[i] = swayType;
		}
	}
}
