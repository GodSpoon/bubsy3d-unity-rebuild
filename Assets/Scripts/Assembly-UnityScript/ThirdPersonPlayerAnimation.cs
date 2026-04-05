using UnityEngine;
public class ThirdPersonPlayerAnimation : MonoBehaviour
{
	public float runSpeedScale;

	public float walkSpeedScale;

	public ThirdPersonController playerController;

	public ThirdPersonPlayerAnimation()
	{
		runSpeedScale = 1f;
		walkSpeedScale = 1f;
	}

	public virtual void Start()
	{
		GetComponent<Animation>().wrapMode = WrapMode.Loop;
		GetComponent<Animation>()["Glide"].layer = 15;
		GetComponent<Animation>()["run"].layer = -1;
		GetComponent<Animation>()["idle"].layer = -2;
		GetComponent<Animation>().SyncLayer(-1);
		GetComponent<Animation>()["jump"].layer = 10;
		GetComponent<Animation>()["jump"].wrapMode = WrapMode.ClampForever;
		GetComponent<Animation>().Stop();
		GetComponent<Animation>().Play("idle");
		SetAnimName("idle");
	}

	public virtual void Update()
	{
		float speed = playerController.GetSpeed();
		if (!(speed <= 0.1f))
		{
			GetComponent<Animation>().CrossFade("run");
			GetComponent<Animation>().Blend("jump", 0f);
			SetAnimName("run");
		}
		else
		{
			GetComponent<Animation>().Blend("run", 0f, 0.3f);
			SetAnimName("idle");
		}
		GetComponent<Animation>()["run"].normalizedSpeed = runSpeedScale;
		if (playerController.isGliding)
		{
			GetComponent<Animation>().CrossFade("Glide", 0.1f);
			SetAnimName("Glide");
		}
		else if (playerController.IsJumping())
		{
			GetComponent<Animation>().CrossFade("jump", 0.1f);
			SetAnimName("jump");
		}
		else
		{
			GetComponent<Animation>().Stop("Glide");
			GetComponent<Animation>().CrossFade("idle", 0.1f);
		}
	}

	public virtual void DidLand()
	{
	}

	public virtual void DidButtStomp()
	{
	}

	public virtual void Slam()
	{
	}

	public virtual void DidWallJump()
	{
	}

	public virtual void SetAnimName(string animName)
	{
		VarShare.animName = animName;
	}

	public virtual void Main()
	{
	}
}
