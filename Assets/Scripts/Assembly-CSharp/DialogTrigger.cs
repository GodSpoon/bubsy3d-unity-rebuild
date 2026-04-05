using UnityEngine;
public class DialogTrigger : MonoBehaviour
{
	public string text = string.Empty;

	public float lifeTime = 10f;

	public bool once = true;

	public float scale = 1f;

	public Transform customTransform;

	public float boxHeightOffset = 1f;

	private void Start()
	{
		if ((bool)GetComponent<Renderer>())
		{
			GetComponent<Renderer>().enabled = false;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("bubsy"))
		{
			Trigger();
		}
	}

	public void Trigger()
	{
		Transform target = ((!customTransform) ? GameObject.Find("bubsy").transform : customTransform);
		DialogBox.Show(text, lifeTime, target, scale, boxHeightOffset);
		if (once)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
