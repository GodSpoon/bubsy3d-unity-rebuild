using UnityEngine;
using System.Collections.Generic;
using System;
public class FunFactController : MonoBehaviour
{
	[Serializable]
	public class FunFact
	{
		public string TitleText;

		public string BodyText;
	}

	public class FunFactPopup
	{
		public FunFact Fact;

		public Rect WindowRect;

		private Rect FullRect;

		public bool MarkedForDeletion;

		private int ID;

		private float animT;

		public FunFactPopup(Rect rect)
		{
			FullRect = rect;
			WindowRect = new Rect(rect);
			WindowRect.width = 16f;
			WindowRect.height = 16f;
			ID = UnityEngine.Random.Range(100, int.MaxValue);
		}

		public void Draw()
		{
			string text = Fact.TitleText ?? "Fun Fact";
			if (animT < 1f)
			{
				animT += Time.deltaTime;
				WindowRect.width = Mathf.Lerp(16f, FullRect.width, animT);
				WindowRect.height = Mathf.Lerp(16f, FullRect.height, animT);
			}
			WindowRect = GUI.Window(ID, WindowRect, DoMyWindow, text);
		}

		private void DoMyWindow(int windowID)
		{
			Rect position = new Rect(WindowRect.width - 16f, 0f, 16f, 16f);
			if (GUI.Button(position, "X"))
			{
				MarkedForDeletion = true;
			}
			GUILayout.Label(Fact.BodyText);
			GUI.DragWindow();
		}
	}

	private static FunFactController _instance;

	public AudioClip AppearSound;

	private List<FunFactPopup> ActivePopups = new List<FunFactPopup>();

	private bool needsCleaning;

	public static FunFactController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("FunFactController").AddComponent<FunFactController>();
			}
			return _instance;
		}
	}

	private void Awake()
	{
		AppearSound = Resources.Load<AudioClip>("Sound/commentary_popup_alt");
	}

	public void AddFact(FunFact fact)
	{
		Rect rect = new Rect(0f, 0f, 256f, 128f);
		rect.x = UnityEngine.Random.Range(0f, (float)Screen.width - rect.width);
		rect.y = UnityEngine.Random.Range(0f, (float)Screen.height - rect.height);
		FunFactPopup funFactPopup = new FunFactPopup(rect);
		funFactPopup.Fact = fact;
		FunFactPopup item = funFactPopup;
		ActivePopups.Add(item);
		if (AppearSound != null)
		{
			AudioSource.PlayClipAtPoint(AppearSound, Camera.main.transform.position, 100f);
		}
	}

	public void AddFact(string title, string body)
	{
		FunFact funFact = new FunFact();
		funFact.BodyText = body;
		funFact.TitleText = title;
		FunFact fact = funFact;
		AddFact(fact);
	}

	private void Update()
	{
		if (!needsCleaning)
		{
			return;
		}
		List<FunFactPopup> list = new List<FunFactPopup>();
		foreach (FunFactPopup activePopup in ActivePopups)
		{
			if (!activePopup.MarkedForDeletion)
			{
				list.Add(activePopup);
			}
		}
		ActivePopups = list;
		needsCleaning = false;
	}

	private void OnGUI()
	{
		foreach (FunFactPopup activePopup in ActivePopups)
		{
			activePopup.Draw();
			if (activePopup.MarkedForDeletion)
			{
				needsCleaning = true;
			}
		}
	}
}
