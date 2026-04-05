using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public class CheatCoder : MonoBehaviour
{
	public AudioClip goodLetterClip;

	public AudioClip badLetterClip;

	public AudioClip successClip;

	public TextMesh textMesh;

	public TextMesh shadowMesh;

	private string _curString = string.Empty;

	private string curString;

	private bool ok;

	private Dictionary<string, Action> _betterCheatSystem = new Dictionary<string, Action>();

	public string drawString
	{
		get
		{
			return _curString;
		}
		set
		{
			string text = value;
			shadowMesh.text = text;
			text = text;
			textMesh.text = text;
			_curString = text;
		}
	}

	private Color drawColor
	{
		get
		{
			return textMesh.color;
		}
		set
		{
			textMesh.color = value;
		}
	}

	private void Awake()
	{
		Reset();
	}

	private void Update()
	{
		CheckInput();
	}

	private void CheckInput()
	{
		string inputString = Input.inputString;
		if (string.IsNullOrEmpty(inputString))
		{
			return;
		}
		string text = curString;
		string text2 = inputString;
		foreach (char c in text2)
		{
			char c2 = c;
			if (char.IsLetterOrDigit(c2))
			{
				if (char.IsLetter(c2))
				{
					c2 = char.ToLower(c2);
				}
			}
			else if (c2 != ' ')
			{
				PlaySound(badLetterClip, c2);
				continue;
			}
			text += c2;
			if (CheckString(text))
			{
				break;
			}
		}
	}

	private bool CheckString(string txt)
	{
		if (CodeChecker.IsRawInputBad(txt))
		{
			OnFail(txt.Last());
			return false;
		}
		curString = txt;
		if (CodeChecker.IsRawInputComplete(txt))
		{
			OnSuccess(txt.Last());
			return false;
		}
		OnGoodLetter(txt.Last());
		return true;
	}

	private void OnGoodLetter(char c)
	{
		if (!ok)
		{
			drawString = string.Empty + c;
			ok = true;
		}
		drawString = curString;
		drawColor = Color.green;
		PlaySound(goodLetterClip, c);
	}

	private void OnSuccess(char c)
	{
		string text = DoCheat(curString);
		drawString = text;
		curString = string.Empty;
		ok = true;
		drawColor = Color.blue;
		PlaySound(successClip, c);
		Reset();
	}

	private void OnFail(char c)
	{
		if (ok)
		{
			drawString = string.Empty;
			ok = false;
		}
		curString = string.Empty;
		drawString += c;
		if (drawString.Length > 12)
		{
			drawString = drawString.Substring(drawString.Length - 12);
		}
		drawColor = Color.red;
		PlaySound(badLetterClip, c);
		Reset();
	}

	private void Reset()
	{
	}

	private float CharToPitch(char c)
	{
		return 0.75f + (float)(c - 46) / 64f;
	}

	private void PlaySound(AudioClip clip)
	{
		PlaySound(clip, 1f);
	}

	private void PlaySound(AudioClip clip, char c)
	{
		PlaySound(clip, CharToPitch(c));
	}

	private void PlaySound(AudioClip clip, float pitch)
	{
		GetComponent<AudioSource>().clip = clip;
		GetComponent<AudioSource>().pitch = pitch;
		GetComponent<AudioSource>().Play();
	}

	private string DoCheat(string cheatCode)
	{
		string hash = CodeChecker.GetHash(cheatCode);
		List<CodeEngine.CodeAction> list = CodeChecker.TryGetCodeActions(hash);
		if (list != null)
		{
			string text = null;
			foreach (CodeEngine.CodeAction item in list)
			{
				text = ((string)CodeEngine.ExecuteCodeAction(item)) ?? text;
			}
			if (text != null)
			{
				return text;
			}
		}
		else
		{
			Debug.LogError("couldnt find " + hash);
		}
		return cheatCode;
	}
}
