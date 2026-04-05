using UnityEngine;
public class MakeBubsyPlayable : MonoBehaviour
{
	public ThirdPersonController bub;

	public virtual void Start()
	{
		bub.isControllable = true;
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}
