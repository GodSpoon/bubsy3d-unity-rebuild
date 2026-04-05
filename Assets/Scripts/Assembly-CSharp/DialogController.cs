using UnityEngine;
using System;

public class DialogController : MonoBehaviour
{
	public static DialogController instance;

	public DialogBox dialogBoxPrefab;

	public event EventHandler AllDialogHidden;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	public void HideAllDialog()
	{
		if (this.AllDialogHidden != null)
		{
			this.AllDialogHidden(this, null);
		}
	}
}
