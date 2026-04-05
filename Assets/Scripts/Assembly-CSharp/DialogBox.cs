using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
public class DialogBox : MonoBehaviour
{
	public static Dictionary<Transform, DialogBox> boxDic = new Dictionary<Transform, DialogBox>();

	public float destroyTimer;

	public string wantedText;

	public int currentIndex;

	private float realIndex;

	public float textSpeed = 16f;

	public float wrapWidth = 3f;

	public Transform target;

	public PhoneLabel textLabel;

	public AudioSource source;

	public AudioClip letterClip;

	public bool hiding;

	public bool showing;

	private float boxHeightOffset = 1f;

	private Vector3 moveVel;

	public string textString
	{
		get
		{
			return textLabel.text;
		}
		set
		{
			textLabel.text = value;
		}
	}

	public static DialogBox Show(string text, float lifeTime, Transform target, float scale = 1f, float heightOffset = 1f)
	{
		DialogBox dialogBox = UnityEngine.Object.Instantiate(DialogController.instance.dialogBoxPrefab);
		dialogBox.transform.localScale = new Vector3(scale, scale, scale);
		dialogBox.destroyTimer = lifeTime;
		dialogBox.wrapWidth *= scale;
		dialogBox.wantedText = text;
		dialogBox.currentIndex = 0;
		dialogBox.realIndex = 0f;
		dialogBox.target = target;
		dialogBox.boxHeightOffset = heightOffset;
		dialogBox.showing = true;
		dialogBox.StartCoroutine(dialogBox.Co_Show());
		if (boxDic.ContainsKey(target))
		{
			if (boxDic[target] != null)
			{
				boxDic[target].StartHide();
			}
			boxDic[target] = dialogBox;
		}
		else
		{
			boxDic.Add(target, dialogBox);
		}
		return dialogBox;
	}

	private void Awake()
	{
		DialogController.instance.AllDialogHidden += DialogHiddenHandler;
	}

	private void OnDestroy()
	{
		DialogController.instance.AllDialogHidden -= DialogHiddenHandler;
	}

	private void Start()
	{
		textLabel.wrapwidth = wrapWidth;
	}

	private void Update()
	{
		if (!hiding && !showing)
		{
			HandleText();
		}
	}

	private void HandleText()
	{
		if (currentIndex < wantedText.Length)
		{
			realIndex += Time.deltaTime * textSpeed;
		}
		realIndex = Mathf.Min(realIndex, wantedText.Length);
		int num = Mathf.CeilToInt(realIndex);
		if (num != currentIndex)
		{
			currentIndex = num;
			textString = wantedText.Substring(0, num);
			source.clip = letterClip;
			source.Play();
		}
		destroyTimer -= Time.deltaTime;
		if (destroyTimer <= 0f)
		{
			StartHide();
		}
	}

	private void DialogHiddenHandler(object sender, EventArgs eventArgs)
	{
		if (showing && !hiding)
		{
			StartHide();
		}
	}

	private void StartHide()
	{
		hiding = true;
		StopCoroutine("Co_Show");
		StartCoroutine(Co_Hide());
	}

	private void LateUpdate()
	{
		PlaceOnScreen();
	}

	public void PlaceOnScreen()
	{
		Vector3 position = target.position + Vector3.up * boxHeightOffset;
		if (VarShare.gunMode && target.CompareTag("Player"))
		{
			position += Camera.main.transform.forward * 4f * base.transform.localScale.x;
			position -= Vector3.up * 0.06f;
		}
		base.transform.position = position;
		base.transform.LookAt(Camera.main.transform.position);
	}

	private IEnumerator Co_Show()
	{
		Vector3 wantedScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
		while (base.transform.localScale.x < wantedScale.x - 0.05f)
		{
			base.transform.localScale = Vector3.SmoothDamp(base.transform.localScale, wantedScale, ref moveVel, Time.deltaTime * 3f, 5f);
			yield return null;
		}
		base.transform.localScale = wantedScale;
		moveVel = Vector3.zero;
		showing = false;
	}

	private IEnumerator Co_Hide()
	{
		while (base.transform.localScale.x > 0.1f)
		{
			base.transform.localScale = Vector3.SmoothDamp(base.transform.localScale, Vector3.zero, ref moveVel, Time.deltaTime * 3f, 4f);
			yield return null;
		}
		yield return null;
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
