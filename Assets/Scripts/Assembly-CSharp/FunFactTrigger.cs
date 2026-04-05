using UnityEngine;
	public class FunFactTrigger : MonoBehaviour
	{
		public bool oneTime = true;

		public string Title;

		[TextArea]
		public string Body;

		public bool IgnoreCheatCode;

		public bool AutoTrigger;

		private void Awake()
		{
			base.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
			if (AutoTrigger)
			{
				Invoke("Trigger", 2f);
			}
		}

		protected virtual void OnTriggerEnter(Collider other)
		{
			if ((VarShare.funFacts || IgnoreCheatCode) && other.name.StartsWith("bubsy"))
			{
				Trigger();
			}
		}

		public virtual void Trigger()
		{
			string title = ((!string.IsNullOrEmpty(Title)) ? Title : "Fun Fact");
			FunFactController.Instance.AddFact(title, Body);
			if (oneTime)
			{
				GetComponent<Collider>().enabled = false;
				base.enabled = false;
			}
		}
	}
