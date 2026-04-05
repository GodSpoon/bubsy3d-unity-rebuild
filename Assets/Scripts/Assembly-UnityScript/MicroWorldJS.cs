using UnityEngine;
using UnityEngine.SceneManagement;

public class MicroWorldJS : MonoBehaviour
{
	public ThirdPersonController bubsy;

	public float microWalkSpeed = 0.3f;
	public float microTrotSpeed = 0.4f;
	public float microRunSpeed = 0.6f;
	public float microInAirControlAcel = 1f;
	public float microJumpHeight = 0.02f;
	public float microExtraJump = 0.5f;
	public float microGravity = 10f;
	public float microControlledGravity = 1f;

	private float defaultWalkSpeed;
	private float defaultTrotSpeed;
	private float defaultRunSpeed;
	private float defaultInAirControlAcel;
	private float defaultJumpHeight;
	private float defaultExtraJump;
	private float defaultGravity;
	private float defaultControlledGravity;

	public void Start()
	{
		bubsy = (ThirdPersonController)UnityEngine.Object.FindObjectOfType(typeof(ThirdPersonController));
		defaultWalkSpeed = bubsy.walkSpeed;
		defaultTrotSpeed = bubsy.trotSpeed;
		defaultRunSpeed = bubsy.runSpeed;
		defaultInAirControlAcel = bubsy.inAirControlAcceleration;
		defaultJumpHeight = bubsy.jumpHeight;
		defaultExtraJump = bubsy.extraJumpHeight;
		defaultGravity = bubsy.gravity;
		defaultControlledGravity = bubsy.controlledDescentGravity;
	}

	public void Update()
	{
		float t = VarShare.microWorldTime;
		bubsy.walkSpeed = Mathf.Lerp(defaultWalkSpeed, microWalkSpeed, t);
		bubsy.trotSpeed = Mathf.Lerp(defaultTrotSpeed, microTrotSpeed, t);
		bubsy.runSpeed = Mathf.Lerp(defaultRunSpeed, microRunSpeed, t);
		bubsy.inAirControlAcceleration = Mathf.Lerp(defaultInAirControlAcel, microInAirControlAcel, t);
		bubsy.jumpHeight = Mathf.Lerp(defaultJumpHeight, microJumpHeight, t);
		bubsy.extraJumpHeight = Mathf.Lerp(defaultExtraJump, microExtraJump, t);
		bubsy.gravity = Mathf.Lerp(defaultGravity, microGravity, t);
		bubsy.controlledDescentGravity = Mathf.Lerp(defaultControlledGravity, microControlledGravity, t);
	}
}
