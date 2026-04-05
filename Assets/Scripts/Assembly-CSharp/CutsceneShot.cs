using UnityEngine;
public struct CutsceneShot
{
	public string text;

	[Tooltip("X = time the bubble is up, Y = delay before next dialog")]
	public Vector2 time;

	public ApplebeesRetrospective.CutsceneActor actor;
}
