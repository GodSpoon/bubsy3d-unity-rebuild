using UnityEngine;
using UnityEngine.SceneManagement;

public class ThirdPersonController : MonoBehaviour
{
	public float walkSpeed;

	public float trotSpeed;

	public float runSpeed;

	public float inAirControlAcceleration;

	public float jumpHeight;

	public float extraJumpHeight;

	public float gravity;

	public float controlledDescentGravity;

	public float speedSmoothing;

	public float rotateSpeed;

	public float trotAfterSeconds;

	public bool canJump;

	public bool canControlDescent;

	public bool canWallJump;

	private bool fan;

	private int fanPush;

	private float jumpRepeatTime;

	private float wallJumpTimeout;

	private float jumpTimeout;

	private float groundedTimeout;

	private float lockCameraTimer;

	private Vector3 moveDirection;

	private float verticalSpeed;

	private float moveSpeed;

	private CollisionFlags collisionFlags;

	private bool jumping;

	private bool jumpingReachedApex;

	private bool movingBack;

	private bool isMoving;

	private float walkTimeStart;

	private float lastJumpButtonTime;

	private float lastJumpTime;

	private Vector3 wallJumpContactNormal;

	private float wallJumpContactNormalHeight;

	private float lastJumpStartHeight;

	private float touchWallJumpTime;

	private Vector3 inAirVelocity;

	private float lastGroundedTime;

	private float lean;

	private bool slammed;

	public bool isControllable;

	public bool isGliding;

	public AudioClip jumpSound;

	public AudioClip landSound;

	public AudioClip glideSound;

	private float myPitch;

	private Transform animTransform;

	private Vector3 wantedAnimScale;

	public ThirdPersonController()
	{
		walkSpeed = 3f;
		trotSpeed = 4f;
		runSpeed = 6f;
		inAirControlAcceleration = 3f;
		jumpHeight = 0.5f;
		extraJumpHeight = 2.5f;
		gravity = 20f;
		controlledDescentGravity = 2f;
		speedSmoothing = 10f;
		rotateSpeed = 500f;
		trotAfterSeconds = 3f;
		canJump = true;
		canControlDescent = true;
		jumpRepeatTime = 0.05f;
		wallJumpTimeout = 0.15f;
		jumpTimeout = 0.15f;
		groundedTimeout = 0.25f;
		moveDirection = Vector3.zero;
		lastJumpButtonTime = -10f;
		lastJumpTime = -1f;
		touchWallJumpTime = -1f;
		inAirVelocity = Vector3.zero;
		isControllable = true;
		myPitch = 1f;
	}

	public virtual void Awake()
	{
		moveDirection = transform.TransformDirection(Vector3.forward);
		if (VarShare.bigMode)
		{
			transform.localScale *= 2f;
			myPitch *= 0.5f;
		}
		if (VarShare.tinyMode)
		{
			transform.localScale *= 0.5f;
			myPitch *= 1.5f;
		}
		if (VarShare.microMode)
		{
			transform.localScale *= 0.3f;
			myPitch *= 1.5f;
		}
		if (VarShare.pancakeMode)
		{
			Vector3 localScale = transform.localScale;
			localScale.y *= 0.5f;
			transform.localScale = localScale;
			myPitch *= 0.9f;
		}
		if (VarShare.strawMode)
		{
			Vector3 localScale2 = transform.localScale;
			localScale2.x *= 0.5f;
			localScale2.z *= 0.5f;
			localScale2.y *= 1.25f;
			transform.localScale = localScale2;
			myPitch *= 1.2f;
		}
		if (VarShare.nanoMode)
		{
			transform.localScale *= 0.05f;
			myPitch *= 1.75f;
		}
		if (VarShare.bigHeadMode)
		{
			VarShare.FindTransform(transform, "head").localScale *= 2f;
		}
		if (VarShare.backwardsMode)
		{
			Vector3 localScale3 = transform.localScale;
			localScale3.z *= -1f;
			transform.localScale = localScale3;
		}
		GetComponent<AudioSource>().pitch = myPitch;
		animTransform = transform.GetChild(0);
		wantedAnimScale = animTransform.localScale;
		if (VarShare.wendyMode && !(Physics.gravity.y <= 0f))
		{
			gravity *= -1f;
			wantedAnimScale.y *= -1f;
		}
		if (VarShare.iceMode)
		{
			runSpeed *= 2f;
		}
		if (!(SceneManager.GetActiveScene().name != "hell") || this.gameObject.name.Contains("_dont_copy"))
		{
			return;
		}
		for (int i = 0; i < VarShare.multiBubs; i++)
		{
			string text = this.gameObject.name;
			this.gameObject.name = this.gameObject.name + "_dont_copy";
			GameObject gameObject = UnityEngine.Object.Instantiate(this.gameObject);
			Vector3 position = Vector3.up * 2f;
			position += UnityEngine.Random.onUnitSphere * 1.5f;
			position += transform.position;
			gameObject.transform.position = position;
			AudioListener componentInChildren = GetComponentInChildren<AudioListener>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = false;
			}
			this.gameObject.name = text;
		}
	}

	public virtual void HidePlayer()
	{
		Debug.Log("hide player", this);
		transform.Find("bubsy_idle").gameObject.SetActive(value: false);
		isControllable = false;
	}

	public virtual void ShowPlayer()
	{
		transform.Find("bubsy_idle").gameObject.SetActive(value: true);
		isControllable = true;
	}

	public virtual void UpdateSmoothedMovementDirection()
	{
		Transform transform = Camera.main.transform;
		bool flag = IsGrounded();
		Vector3 vector = transform.TransformDirection(Vector3.forward);
		vector.y = 0f;
		vector = vector.normalized;
		Vector3 vector2 = new Vector3(vector.z, 0f, 0f - vector.x);
		float num = Input.GetAxisRaw("Vertical");
		float num2 = Input.GetAxisRaw("Horizontal");
		if (VarShare.spinCycle)
		{
			if (flag)
			{
				num = 0f;
				num2 = 1f;
			}
			else
			{
				num = 1f;
				num2 = 0f;
			}
		}
		if (!(num >= -0.2f))
		{
			movingBack = true;
		}
		else
		{
			movingBack = false;
		}
		bool flag2 = isMoving;
		bool num3 = Mathf.Abs(num2) > 0.1f;
		if (!num3)
		{
			num3 = Mathf.Abs(num) > 0.1f;
		}
		isMoving = num3;
		Vector3 vector3 = num2 * vector2 + num * vector;
		if (flag)
		{
			lockCameraTimer += Time.deltaTime;
			if (isMoving != flag2)
			{
				lockCameraTimer = 0f;
			}
			if (vector3 != Vector3.zero)
			{
				if (!(moveSpeed >= walkSpeed * 0.9f) && flag)
				{
					moveDirection = vector3.normalized;
				}
				else
				{
					moveDirection = Vector3.RotateTowards(moveDirection, vector3, rotateSpeed * (Mathf.PI / 180f) * Time.deltaTime, 1000f);
					moveDirection = moveDirection.normalized;
				}
			}
			float t = speedSmoothing * Time.deltaTime;
			float num4 = Mathf.Min(vector3.magnitude, 1f);
			num4 = ((Time.time - trotAfterSeconds <= walkTimeStart) ? (num4 * walkSpeed) : (num4 * trotSpeed));
			if (VarShare.iceMode && isControllable)
			{
				moveSpeed = Mathf.Lerp(moveSpeed, Mathf.Max(moveSpeed, num4 * (1f + Time.deltaTime * 2f)), t);
			}
			else
			{
				moveSpeed = Mathf.Lerp(moveSpeed, num4, t);
			}
			if (!(moveSpeed >= walkSpeed * 0.3f))
			{
				walkTimeStart = Time.time;
			}
		}
		else
		{
			if (jumping)
			{
				lockCameraTimer = 0f;
			}
			if (isMoving)
			{
				inAirVelocity += vector3.normalized * Time.deltaTime * inAirControlAcceleration;
			}
		}
	}

	public virtual void ApplyWallJump()
	{
		if (!jumping)
		{
			return;
		}
		if (collisionFlags == CollisionFlags.Sides)
		{
			touchWallJumpTime = Time.time;
		}
		bool num = lastJumpButtonTime > touchWallJumpTime - wallJumpTimeout;
		if (num)
		{
			num = lastJumpButtonTime < touchWallJumpTime + wallJumpTimeout;
		}
		if (num && lastJumpTime + jumpRepeatTime <= Time.time)
		{
			if (!(Mathf.Abs(wallJumpContactNormal.y) >= 0.2f))
			{
				wallJumpContactNormal.y = 0f;
				moveDirection = wallJumpContactNormal.normalized;
				moveSpeed = Mathf.Clamp(moveSpeed * 1.5f, trotSpeed, runSpeed);
			}
			else
			{
				moveSpeed = 0f;
			}
			verticalSpeed = CalculateJumpVerticalSpeed(jumpHeight);
			DidJump();
			SendMessage("DidWallJump", null, SendMessageOptions.DontRequireReceiver);
		}
	}

	public virtual void ApplyJumping()
	{
		if (lastJumpTime + jumpRepeatTime <= Time.time && IsGrounded() && canJump && !(Time.time >= lastJumpButtonTime + jumpTimeout))
		{
			verticalSpeed = CalculateJumpVerticalSpeed(jumpHeight);
			SendMessage("DidJump", SendMessageOptions.DontRequireReceiver);
		}
	}

	public virtual void ApplyGravity()
	{
		if (!isControllable)
		{
			return;
		}
		bool button = Input.GetButton("Jump");
		int num = (canControlDescent ? 1 : 0);
		if (num != 0)
		{
			num = (((gravity >= 0f) ? (!(verticalSpeed > 0f)) : (!(verticalSpeed < 0f))) ? 1 : 0);
		}
		if (num != 0)
		{
			num = (button ? 1 : 0);
		}
		if (num != 0)
		{
			num = (jumping ? 1 : 0);
		}
		bool flag = (byte)num != 0;
		if (jumping && !jumpingReachedApex && ((gravity >= 0f) ? (!(verticalSpeed > 0f)) : (!(verticalSpeed < 0f))))
		{
			jumpingReachedApex = true;
			SendMessage("DidJumpReachApex", SendMessageOptions.DontRequireReceiver);
		}
		int num2 = (IsJumping() ? 1 : 0);
		if (num2 != 0)
		{
			num2 = (((gravity >= 0f) ? (verticalSpeed > 0f) : (verticalSpeed < 0f)) ? 1 : 0);
		}
		if (num2 != 0)
		{
			num2 = (button ? 1 : 0);
		}
		if (num2 != 0)
		{
			num2 = ((transform.position.y < lastJumpStartHeight + extraJumpHeight) ? 1 : 0);
		}
		bool flag2 = (byte)num2 != 0;
		if (flag)
		{
			float num3 = controlledDescentGravity;
			num3 += (float)fanPush;
			isGliding = true;
			verticalSpeed -= num3 * Time.deltaTime;
		}
		else if (!flag2)
		{
			if (IsGrounded())
			{
				verticalSpeed = 0f;
				isGliding = false;
			}
			else
			{
				verticalSpeed -= gravity * Time.deltaTime;
				isGliding = false;
			}
		}
	}

	public virtual void FixedUpdate()
	{
		if (fan)
		{
			fanPush = -800;
		}
		else if (!((float)fanPush >= 0f))
		{
			fanPush = (int)((float)fanPush + 10000f * Time.deltaTime);
		}
		else
		{
			fanPush = 0;
		}
		fan = false;
	}

	public virtual float CalculateJumpVerticalSpeed(float targetJumpHeight)
	{
		return Mathf.Sqrt(2f * targetJumpHeight * Mathf.Abs(gravity)) * Mathf.Sign(gravity);
	}

	public virtual void PlaySound(AudioClip clip)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = transform.position;
		AudioSource audioSource = (AudioSource)gameObject.AddComponent(typeof(AudioSource));
		audioSource.pitch = myPitch;
		audioSource.clip = clip;
		audioSource.Play();
		UnityEngine.Object.Destroy(gameObject, clip.length / myPitch + 0.25f);
	}

	public virtual void DidJump()
	{
		jumping = true;
		jumpingReachedApex = false;
		lastJumpTime = Time.time;
		lastJumpStartHeight = transform.position.y;
		touchWallJumpTime = -1f;
		lastJumpButtonTime = -10f;
		if (jumpSound != null)
		{
			PlaySound(jumpSound);
		}
	}

	public virtual void Update()
	{
		if (!isControllable)
		{
			Input.ResetInputAxes();
		}
		if (Input.GetButtonDown("Jump") || VarShare.elasticBubsy)
		{
			if (VarShare.wendyMode)
			{
				Physics.gravity -= 2f * Vector3.up * Physics.gravity.y;
				gravity *= -1f;
				wantedAnimScale.y *= -1f;
				PlaySound(jumpSound);
			}
			else
			{
				lastJumpButtonTime = Time.time;
			}
		}
		if (animTransform.localScale != wantedAnimScale)
		{
			animTransform.localScale = Vector3.MoveTowards(animTransform.localScale, wantedAnimScale, Time.deltaTime * 3f);
		}
		UpdateSmoothedMovementDirection();
		ApplyGravity();
		if (canWallJump)
		{
			ApplyWallJump();
		}
		ApplyJumping();
		Vector3 vector = moveDirection * moveSpeed + new Vector3(0f, verticalSpeed, 0f) + inAirVelocity;
		vector *= Time.deltaTime;
		CharacterController characterController = (CharacterController)GetComponent(typeof(CharacterController));
		wallJumpContactNormal = Vector3.zero;
		collisionFlags = characterController.Move(vector);
		if (IsGrounded())
		{
			if (slammed)
			{
				slammed = false;
				characterController.height = 2f;
				float y = transform.position.y + 0.75f;
				Vector3 position = transform.position;
				float num = (position.y = y);
				Vector3 vector2 = (transform.position = position);
			}
			transform.rotation = Quaternion.LookRotation(moveDirection);
		}
		else if (!slammed)
		{
			Vector3 forward = vector;
			forward.y = 0f;
			if (!(forward.sqrMagnitude <= 0.001f))
			{
				transform.rotation = Quaternion.LookRotation(forward);
			}
		}
		if (IsGrounded())
		{
			if (VarShare.elasticBubsy)
			{
				verticalSpeed = Mathf.Max(1f, Mathf.Abs(verticalSpeed));
				inAirVelocity = Vector3.zero;
				lastGroundedTime = Time.time;
				collisionFlags = characterController.Move(Vector3.up * verticalSpeed * Time.deltaTime);
				jumping = true;
			}
			else
			{
				lastGroundedTime = Time.time;
				inAirVelocity = Vector3.zero;
				if (jumping)
				{
					jumping = false;
					SendMessage("DidLand", SendMessageOptions.DontRequireReceiver);
				}
			}
		}
		if (!(glideSound != null))
		{
			return;
		}
		if (GetComponent<AudioSource>().isPlaying)
		{
			if (!isGliding)
			{
				GetComponent<AudioSource>().Stop();
			}
		}
		else if (isGliding)
		{
			GetComponent<AudioSource>().loop = true;
			GetComponent<AudioSource>().clip = glideSound;
			GetComponent<AudioSource>().Play();
		}
	}

	public virtual void DidLand()
	{
		if (landSound != null)
		{
			PlaySound(landSound);
		}
	}

	public virtual void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (!((gravity >= 0f) ? (hit.moveDirection.y > 0.01f) : (hit.moveDirection.y < -0.01f)))
		{
			wallJumpContactNormal = hit.normal;
		}
	}

	public virtual float GetSpeed()
	{
		return moveSpeed;
	}

	public virtual bool IsJumping()
	{
		bool num = jumping;
		if (num)
		{
			num = !slammed;
		}
		return num;
	}

	public virtual bool IsGrounded()
	{
		return ((uint)collisionFlags & (uint)((gravity >= 0f) ? 4 : 2)) != 0;
	}

	public virtual void SuperJump(float height)
	{
		verticalSpeed = CalculateJumpVerticalSpeed(height);
		collisionFlags = CollisionFlags.None;
		SendMessage("DidJump", SendMessageOptions.DontRequireReceiver);
	}

	public virtual void SuperJump(float height, Vector3 jumpVelocity)
	{
		verticalSpeed = CalculateJumpVerticalSpeed(height);
		inAirVelocity = jumpVelocity;
		collisionFlags = CollisionFlags.None;
		SendMessage("DidJump", SendMessageOptions.DontRequireReceiver);
	}

	public virtual void Slam(Vector3 direction)
	{
		verticalSpeed = CalculateJumpVerticalSpeed(1f);
		inAirVelocity = direction * 6f;
		direction.y = 0.6f;
		Quaternion.LookRotation(-direction);
		CharacterController characterController = (CharacterController)GetComponent(typeof(CharacterController));
		characterController.height = 0.5f;
		slammed = true;
		collisionFlags = CollisionFlags.None;
		SendMessage("DidJump", SendMessageOptions.DontRequireReceiver);
	}

	public virtual void IsHittingFan()
	{
		fan = true;
	}

	public virtual Vector3 GetDirection()
	{
		return moveDirection;
	}

	public virtual bool IsMovingBackwards()
	{
		return movingBack;
	}

	public virtual float GetLockCameraTimer()
	{
		return lockCameraTimer;
	}

	public virtual bool IsMoving()
	{
		return Mathf.Abs(Input.GetAxisRaw("Vertical")) + Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.5f;
	}

	public virtual bool HasJumpReachedApex()
	{
		return jumpingReachedApex;
	}

	public virtual bool IsGroundedWithTimeout()
	{
		return lastGroundedTime + groundedTimeout > Time.time;
	}

	public virtual bool IsControlledDescent()
	{
		bool button = Input.GetButton("Jump");
		int num = (canControlDescent ? 1 : 0);
		if (num != 0)
		{
			num = (((gravity >= 0f) ? (!(verticalSpeed > 0f)) : (!(verticalSpeed < 0f))) ? 1 : 0);
		}
		if (num != 0)
		{
			num = (button ? 1 : 0);
		}
		if (num != 0)
		{
			num = (jumping ? 1 : 0);
		}
		return (byte)num != 0;
	}

	public virtual void Reset()
	{
		gameObject.tag = "Player";
	}

	public virtual void Main()
	{
	}
}
