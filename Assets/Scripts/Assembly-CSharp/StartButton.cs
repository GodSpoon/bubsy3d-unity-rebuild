using UnityEngine;
public class StartButton : MonoBehaviour
{
	public Loader target;

	public Loader.LoadType LoadType;

	private bool shrinking;

	private void OnMouseOver()
	{
		if (!shrinking)
		{
			base.transform.parent.localScale = Vector3.MoveTowards(base.transform.parent.localScale, Vector3.one * 1.25f, Time.deltaTime * 12f);
		}
	}

	private void OnMouseUpAsButton()
	{
		if (!shrinking)
		{
			target.DoLoad(LoadType);
			shrinking = true;
		}
	}

	private void Update()
	{
		if (shrinking)
		{
			if (base.transform.parent.localScale != Vector3.zero)
			{
				base.transform.parent.localScale = Vector3.MoveTowards(base.transform.parent.localScale, Vector3.zero, Time.deltaTime * 10f);
			}
		}
		else if (base.transform.parent.localScale != Vector3.one)
		{
			base.transform.parent.localScale = Vector3.MoveTowards(base.transform.parent.localScale, Vector3.one, Time.deltaTime * 6f);
		}
	}
}
