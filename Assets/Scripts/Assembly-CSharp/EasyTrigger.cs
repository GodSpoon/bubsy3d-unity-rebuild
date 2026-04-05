using UnityEngine;
using UnityEngine.Events;

	public class EasyTrigger : MonoBehaviour
	{
		public bool oneTime = true;

		public UnityEvent OnTrigger;

		protected virtual void OnTriggerEnter(Collider other)
		{
			if (other.name.StartsWith("bubsy"))
			{
				Trigger();
			}
		}

		public virtual void Trigger()
		{
			OnTrigger.Invoke();
			if (oneTime)
			{
				GetComponent<Collider>().enabled = false;
				base.enabled = false;
			}
		}
	}
