using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

#pragma warning disable CS0618 // 'NetworkPlayer', 'NetworkDisconnection', 'NetworkMessageInfo', 'BitStream', 'RPC' are obsolete: 'The legacy networking system has been removed in Unity 2018.2'
#pragma warning disable CS0619

public class NetPlayer : MonoBehaviour
{
	protected class State
	{
		public Vector3 p;

		public Quaternion r;

		public double t;

		public bool h;

		public char a;

		public char s;

		public State(Vector3 pp, Quaternion rr, double tt, bool hh, char aa, char ss)
		{
			p = pp;
			r = rr;
			t = tt;
			h = hh;
			a = aa;
			s = ss;
		}
	}

	private Transform _player_trans;

	public string userName = string.Empty;

	public string fakeName = string.Empty;

	public string twitterId = string.Empty;

	public float ping = -1f;

	public string netStatus = string.Empty;

	public float mood = 4f;

	public BubsyMode bubsyMode;

	public Animation[] myAnimationList;

	private Animation _myAnimation;

	public NetworkPlayer networkPlayer;

	public int pizzaScore;

	private Color _shirtColor = Color.white;

	private int stateCount;

	private State[] states = new State[25];

	private int m;

	private Vector3 p;

	private Quaternion r;

	private bool h;

	private char a;

	private char s;

	private Vector3 velocity = Vector3.zero;

	public bool updatePosition = true;

	public double netInterp = 0.15000000596046448;

	public bool isResponding;

	private State lastState;

	public bool doPrinting;

	public static Dictionary<string, char> anim_clip_dic = new Dictionary<string, char>();

	private static Dictionary<string, float> anim_speed_dic = new Dictionary<string, float>();

	private static string[] anim_clip_list;

	private char _lastchar;

	private bool isRunning;

	private bool isIdling;

	private static Dictionary<string, char> screen_state_dic;

	private static string[] screen_state_list = new string[8] { "closed", "na", "Twitter", "Cool Cam", "GameScreen", "Mail", "Settings", "Radar" };

	private Transform player_trans
	{
		get
		{
			if (_player_trans == null)
			{
				if (GetComponent<NetworkView>().isMine)
				{
					_player_trans = Networking.instance.player_tran;
				}
				else
				{
					_player_trans = base.transform;
				}
			}
			return _player_trans;
		}
		set
		{
			_player_trans = value;
		}
	}

	public Animation myAnimation
	{
		get
		{
			if ((bool)_myAnimation)
			{
				return _myAnimation;
			}
			return myAnimationList[(int)bubsyMode];
		}
		set
		{
			_myAnimation = value;
		}
	}

	public Color shirtColor
	{
		get
		{
			return _shirtColor;
		}
		set
		{
			Color color = value;
			color.a = shirtColor.a;
			if (bubsyMode == BubsyMode.bubsy)
			{
				Renderer component = myAnimation.transform.Find("pCube1").GetComponent<Renderer>();
				component.materials[0].color = color;
			}
			_shirtColor = color;
		}
	}

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!Networking.batchMode)
		{
			_shirtColor.a = 1f;
		}
		if (GetComponent<NetworkView>().isMine)
		{
			if (!Networking.batchMode && player_trans == null)
			{
				player_trans = Networking.instance.player_tran;
			}
		}
		else if (player_trans == null)
		{
			player_trans = base.transform;
		}
		if (!Networking.batchMode)
		{
			SetupAnimations();
			SetupScreenStates();
		}
		for (int i = 0; i < myAnimationList.Length; i++)
		{
			myAnimationList[i].gameObject.SetActive(i == (int)bubsyMode);
		}
	}

	private void Start()
	{
		GetComponent<NetworkView>().observed = this;
	}

	private void OnNetworkInstantiate(NetworkMessageInfo info)
	{
		if (GetComponent<NetworkView>().isMine)
		{
			GetComponent<NetworkView>().observed = this;
			if (Networking.batchMode)
			{
				player_trans = base.transform;
				GetComponent<NetworkView>().RPC("SetInfoColor", RPCMode.All, networkPlayer, "Host", 0, 0, 0, 0, 0, 0, 0, Vector3.one);
			}
			else
			{
				player_trans = Networking.instance.player_tran;
				myAnimation.enabled = false;
				myAnimation.gameObject.SetActive(false);
				foreach (Transform child in myAnimation.gameObject.transform)
				{
					child.gameObject.SetActive(false);
				}
				myAnimation.gameObject.SetActive(true);
				myAnimation = Networking.instance.player_anim;
				string text = "twittername";
				fakeName = ((VarShare.currentMode != BubsyMode.ghost) ? "Bubsy" : "Ghost") + UnityEngine.Random.Range(1980, 2018);
				text = fakeName;
				string text2 = fakeName;
				networkPlayer = Network.player;
				_shirtColor = VarShare.shirtColor;
				int[] array = ColToInt(shirtColor);
				Vector3 localScale = player_trans.localScale;
				base.transform.localScale = localScale;
				GetComponent<NetworkView>().RPC("SetInfoColor", RPCMode.All, networkPlayer, text2, (int)VarShare.currentMode, array[0], array[1], array[2], base.transform.localScale);
				InvokeRepeating("CheckInfo", 5f + UnityEngine.Random.value, 5f);
			}
		}
		else
		{
			GetComponent<NetworkView>().observed = this;
			player_trans = base.transform;
		}
	}

	private int[] ColToInt(Color col)
	{
		int[] array = new int[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = Mathf.FloorToInt(col[i] * 255f);
		}
		return array;
	}

	private void CheckInfo()
	{
		if (GetComponent<NetworkView>().owner == Network.player && (Network.isClient || Network.isServer))
		{
			string text = fakeName;
			if (userName != text || _shirtColor != VarShare.shirtColor || VarShare.currentMode != bubsyMode || base.transform.localScale != player_trans.localScale)
			{
				string text2 = text;
				string text3 = text;
				networkPlayer = Network.player;
				int[] array = ColToInt(VarShare.shirtColor);
				BubsyMode currentMode = VarShare.currentMode;
				GetComponent<NetworkView>().RPC("SetInfoColor", RPCMode.All, networkPlayer, text2, (int)currentMode, array[0], array[1], array[2], player_trans.localScale);
			}
		}
	}

	private static bool CheckNaN(Vector3 vec)
	{
		for (int i = 0; i < 3; i++)
		{
			if (float.IsNaN(vec[i]))
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckNaN(Quaternion rot)
	{
		for (int i = 0; i < 4; i++)
		{
			if (float.IsNaN(rot[i]))
			{
				return true;
			}
		}
		return false;
	}

	private void Update()
	{
		if (GetComponent<NetworkView>().isMine || !updatePosition || states[10] == null || Networking.batchMode)
		{
			return;
		}
		ping = Mathf.Lerp(ping, (float)(Network.time - states[0].t), Time.deltaTime * 2f);
		double num = Network.time - netInterp;
		if (states[0].t > num)
		{
			for (int i = 0; i < stateCount; i++)
			{
				if (states[i] != null && (states[i].t <= num || i == stateCount - 1))
				{
					State state = states[Mathf.Max(i - 1, 0)];
					State state2 = states[i];
					double num2 = state.t - state2.t;
					float num3 = 0f;
					if (num2 > 9.999999747378752E-05)
					{
						num3 = (float)((num - state2.t) / num2);
					}
					if ((num3 <= 0f || num3 > 1f) && Application.isEditor)
					{
						Debug.LogWarning("t not clamped... " + num3);
					}
					Vector3 vector = Vector3.Lerp(state2.p, state.p, num3);
					Quaternion quaternion = Quaternion.Slerp(state2.r, state.r, num3);
					if (CheckNaN(vector))
					{
						Debug.LogWarning("pos is NaN!");
						vector = player_trans.position;
					}
					if (CheckNaN(quaternion))
					{
						Debug.LogWarning("rot is NaN!");
						quaternion = player_trans.rotation;
					}
					player_trans.position = vector;
					player_trans.rotation = quaternion;
					velocity = (state.p - states[i + 1].p) / (float)(state.t - states[i + 1].t);
					if (num3 <= 0.5f)
					{
						CheckAnimation(state2.a);
						CheckInverting(state2.h);
					}
					else
					{
						CheckAnimation(state.a);
						CheckInverting(state.h);
					}
					if (Application.isEditor && doPrinting)
					{
						Debug.Log("i=" + i + ", t=" + num3 + ", l=" + num2);
					}
					isResponding = true;
					netStatus = string.Empty;
					break;
				}
			}
			return;
		}
		float num4 = (float)(num - states[0].t);
		if (num4 < 1f && states[0] != null && states[1] != null)
		{
			float num5 = (float)(states[0].t - states[1].t);
			Vector3 vector2 = states[0].p - states[1].p;
			if (num5 <= 0f || num5 > 1f)
			{
				num5 = Mathf.Clamp(num5, 0.001f, 1f);
				vector2 = Vector3.zero;
			}
			else
			{
				vector2 /= num5;
			}
			Vector3 vector3 = states[0].p + vector2 * num4;
			if (CheckNaN(vector3))
			{
				Debug.LogWarning("pos is NaN!");
				vector3 = player_trans.position;
			}
			player_trans.position = vector3;
			Quaternion rotation = states[0].r;
			if (CheckNaN(rotation))
			{
				Debug.LogWarning("rot is NaN!");
				rotation = player_trans.rotation;
			}
			player_trans.rotation = rotation;
			CheckAnimation(states[0].a);
			CheckInverting(states[0].h);
			isResponding = true;
			if (num4 < 0.5f)
			{
				netStatus = " .";
			}
			else
			{
				netStatus = " ..";
			}
		}
		else
		{
			netStatus = " ...";
			isResponding = false;
		}
	}

	private void OnSerializeNetworkView(BitStream stream, NetworkMessageInfo info)
	{
		if (GetComponent<NetworkView>().isMine)
		{
			p = player_trans.position;
			r = player_trans.rotation;
			m = 0;
			if (Networking.batchMode)
			{
				h = false;
				a = '\0';
				s = '\0';
			}
			else
			{
				h = Physics.gravity.y > 0f;
				a = GetAnimationChar();
				s = '\0';
			}
			stream.Serialize(ref p);
			stream.Serialize(ref r);
			stream.Serialize(ref m);
			stream.Serialize(ref h);
			stream.Serialize(ref a);
			stream.Serialize(ref s);
			return;
		}
		if (stream.isWriting)
		{
			if (stateCount != 0)
			{
				p = lastState.p;
				r = lastState.r;
				m = (int)((Network.time - lastState.t) * 1000.0);
				h = lastState.h;
				a = lastState.a;
				s = lastState.s;
				stream.Serialize(ref p);
				stream.Serialize(ref r);
				stream.Serialize(ref m);
				stream.Serialize(ref h);
				stream.Serialize(ref a);
				stream.Serialize(ref s);
			}
			return;
		}
		stream.Serialize(ref p);
		stream.Serialize(ref r);
		stream.Serialize(ref m);
		stream.Serialize(ref h);
		stream.Serialize(ref a);
		stream.Serialize(ref s);
		lastState = new State(p, r, info.timestamp - ((!((double)m > 0.0)) ? 0.0 : ((double)m / 1000.0)), h, a, s);
		if (stateCount == 0)
		{
			states[0] = lastState;
		}
		else if (lastState.t > states[0].t)
		{
			if (Application.isEditor && doPrinting)
			{
				MonoBehaviour.print("cool time " + lastState.t + " " + states[0].t);
			}
			for (int num = states.Length - 1; num > 0; num--)
			{
				states[num] = states[num - 1];
			}
			states[0] = lastState;
		}
		else
		{
			if (Application.isEditor && doPrinting)
			{
				MonoBehaviour.print("wow skippin " + lastState.t + " " + states[0].t);
			}
			int num2 = 1;
			for (num2 = 1; num2 < stateCount && (states[num2] == null || !(lastState.t >= states[num2].t)); num2++)
			{
			}
			if (num2 < stateCount)
			{
				for (int num3 = states.Length - 1; num3 > num2; num3--)
				{
					states[num3] = states[num3 - 1];
				}
				states[num2] = lastState;
				if (Application.isEditor && doPrinting)
				{
					MonoBehaviour.print("inserting at " + num2);
				}
			}
		}
		stateCount = Mathf.Min(stateCount + 1, states.Length);
	}

	private void OnDisconnectedFromServer(NetworkDisconnection info)
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnDisable()
	{
		Networking.RemoveNetPlayer(networkPlayer);
	}

	private void SetupAnimations()
	{
		if (anim_clip_list == null)
		{
			anim_clip_list = new string[myAnimation.GetClipCount()];
			int num = 0;
			foreach (AnimationState item in myAnimation)
			{
				anim_clip_list[num] = item.clip.name;
				anim_clip_dic.Add(item.clip.name, (char)num);
				if (anim_speed_dic.ContainsKey(item.name))
				{
					item.speed = anim_speed_dic[item.name];
				}
				else
				{
					item.speed = 1f;
				}
				num++;
			}
		}
		myAnimation.wrapMode = WrapMode.Loop;
		myAnimation["Glide"].layer = 15;
		myAnimation["run"].layer = -1;
		myAnimation["idle"].layer = -2;
		myAnimation.SyncLayer(-1);
		myAnimation["jump"].layer = 10;
		myAnimation["jump"].wrapMode = WrapMode.ClampForever;
		_lastchar = GetAnimationChar();
	}

	private char GetAnimationChar()
	{
		string animName = VarShare.animName;
		if (string.IsNullOrEmpty(animName))
		{
			return _lastchar;
		}
		if (anim_clip_dic.ContainsKey(animName))
		{
			return anim_clip_dic[animName];
		}
		return _lastchar;
	}

	private string GetAnimationClip(char indchar)
	{
		return anim_clip_list[(uint)indchar];
	}

	private void CheckAnimation(char anim_char)
	{
		string animationClip = GetAnimationClip(anim_char);
		if (_lastchar != anim_char && animationClip != "run" && animationClip != "idle")
		{
			myAnimation.CrossFade(animationClip);
			myAnimation[animationClip].time = 0f;
			if (!anim_speed_dic.ContainsKey(animationClip))
			{
				anim_speed_dic.Add(animationClip, VarShare.playerAnim[animationClip].speed);
			}
			myAnimation[animationClip].speed = anim_speed_dic[animationClip];
		}
		if (animationClip != "Glide")
		{
			myAnimation.Stop("Glide");
		}
		if (animationClip != "jump")
		{
			myAnimation.Stop("jump");
		}
		if (animationClip == "run" || animationClip == "idle")
		{
			float sqrMagnitude = velocity.sqrMagnitude;
			if (sqrMagnitude >= 0.01f)
			{
				if (!isRunning)
				{
					myAnimation.Blend("idle", 0f, 0f);
					myAnimation["run"].normalizedSpeed = 1f;
					myAnimation.CrossFade("run");
				}
				isRunning = true;
				isIdling = false;
			}
			else
			{
				if (!isIdling)
				{
					myAnimation.Blend("run", 0f, 0f);
					myAnimation["idle"].normalizedSpeed = 1f;
					myAnimation.CrossFade("idle");
				}
				isIdling = true;
				isRunning = false;
			}
		}
		else
		{
			isRunning = false;
			isIdling = false;
		}
		_lastchar = anim_char;
	}

	private void CheckInverting(bool invert)
	{
		Vector3 localScale = myAnimation.transform.localScale;
		if (localScale.y < 0f != invert)
		{
			localScale.y *= -1f;
			myAnimation.transform.localScale = localScale;
		}
	}

	private void SetupScreenStates()
	{
		if (screen_state_dic == null)
		{
			screen_state_dic = new Dictionary<string, char>();
		}
		if (screen_state_dic.Count == 0)
		{
			for (int i = 0; i < screen_state_list.Length; i++)
			{
				screen_state_dic.Add(screen_state_list[i], (char)i);
			}
		}
	}

	private Vector3 WorldToScreen(Vector3 worldpos)
	{
		Vector3 result = Camera.main.WorldToViewportPoint(worldpos);
		result.y = Mathf.Clamp01(result.y);
		result.x *= Screen.width;
		result.y = (1f - result.y) * (float)Screen.height;
		return result;
	}

	private Rect WorldToScreen(Vector3 worldpos, int width, int height)
	{
		Vector3 vector = WorldToScreen(worldpos);
		Rect result = new Rect(vector.x, vector.y, width, height);
		if (vector.z < 0f)
		{
			result.width *= -1f;
		}
		return result;
	}

	private Rect ClampToScreen(Rect rect)
	{
		rect.x = Mathf.Clamp(rect.x, 0f, (float)Screen.width - rect.width);
		rect.y = Mathf.Clamp(rect.y, 0f, (float)Screen.height - rect.height);
		return rect;
	}

	public void DoAddIcon(string tex)
	{
		Vector3 vector = player_trans.position + Vector3.up * 3f;
		GetComponent<NetworkView>().RPC("AddIcon", RPCMode.All, networkPlayer, vector, tex);
	}

	[RPC]
	public void AddIcon(NetworkPlayer player, Vector3 position, string tex)
	{
		if (!Networking.batchMode)
		{
			Texture2D texture2D = Networking.chat_icon_dic[tex];
		}
	}

	[RPC]
	public void SetInfoColor(NetworkPlayer player, string twitname, int bmode, int r2, int g2, int b2, Vector3 scale)
	{
		networkPlayer = player;
		userName = twitname;
		SetBubsyMode((BubsyMode)bmode);
		SetRobotColor(r2, g2, b2);
		base.transform.localScale = scale;
		if (!Networking.netplayer_dic.ContainsKey(networkPlayer))
		{
			Networking.AddNetPlayer(networkPlayer, this);
		}
	}

	public void SetRobotColor(int r, int g, int b)
	{
		Color color = new Color((float)r / 255f, (float)g / 255f, (float)b / 255f);
		if (GetComponent<NetworkView>().owner == Network.player)
		{
			_shirtColor = color;
		}
		else if (shirtColor != color)
		{
			shirtColor = color;
		}
	}

	public void SetBubsyMode(BubsyMode mode)
	{
		if (bubsyMode != mode)
		{
			myAnimation.gameObject.SetActive(value: false);
			bubsyMode = mode;
			myAnimation.gameObject.SetActive(value: true);
		}
	}

	public void DoChatMessage(string text)
	{
		text = ((!Networking.batchMode) ? string.Format("{0}(Lvl {1}): {2}", userName, PlayerPrefs.GetInt("ghostLevel", 0), text) : $"_SERVER: {text}");
		DoChatMessageRaw(text);
	}

	public void DoChatMessageRaw(string text)
	{
		GetComponent<NetworkView>().RPC("ChatMessage", RPCMode.All, text);
	}

	[RPC]
	public void ChatMessage(string text)
	{
		Networking.AddChatMessage(text);
	}

	public void DoSetMood(int moodind)
	{
		GetComponent<NetworkView>().RPC("SetMood", RPCMode.Others, moodind);
	}

	[RPC]
	public void SetMood(int moodind)
	{
		mood = moodind;
	}

	public void DoSetPizzaScore(int score)
	{
		pizzaScore = score;
		DoSetPizzaScore();
	}

	public void DoSetPizzaScore()
	{
		GetComponent<NetworkView>().RPC("SetPizzaScore", RPCMode.Others, pizzaScore);
	}

	[RPC]
	public void SetPizzaScore(int score)
	{
		pizzaScore = score;
	}

	private void OnPlayerConnected(NetworkPlayer player)
	{
		int[] array = ColToInt(shirtColor);
		GetComponent<NetworkView>().RPC("SetInfoColor", player, networkPlayer, userName, (int)bubsyMode, array[0], array[1], array[2], base.transform.localScale);
		if (GetComponent<NetworkView>().isMine && !string.IsNullOrEmpty(Networking.bundlefile) && Networking.currentscenename == "test")
		{
			GetComponent<NetworkView>().RPC("LoadBundleCommand", player, Networking.bundlefile);
		}
	}

	public void DoSceneCommand(string nam)
	{
		if (GetComponent<NetworkView>().isMine && Network.isServer)
		{
			GetComponent<NetworkView>().RPC("LoadSceneCommand", RPCMode.All, nam);
		}
	}

	[RPC]
	public void LoadSceneCommand(string nam)
	{
		if (SceneManager.GetActiveScene().name != nam)
		{
			Networking.currentscenename = nam;
			if (!Networking.batchMode)
			{
				SceneManager.LoadScene(nam);
			}
		}
	}

	public void DoLoadBundle(string nam)
	{
		if (GetComponent<NetworkView>().isMine && Network.isServer)
		{
			GetComponent<NetworkView>().RPC("LoadBundleCommand", RPCMode.All, nam);
		}
	}

	[RPC]
	public void LoadBundleCommand(string nam)
	{
		Networking.bundlefile = nam;
		if (Networking.batchMode)
		{
			Networking.currentscenename = "test";
		}
		else if (Networking.currentscenename != "test")
		{
			Networking.currentscenename = "test";
			SceneManager.LoadScene("test");
		}
	}

	[RPC]
	public void SendBundleBytes(string nam, byte[] data)
	{
		Debug.Log("i am getting some bundle bytes... " + nam + ", " + data.Length);
		if (nam != Networking.bundlefile)
		{
			Debug.LogWarning("i was expecting " + Networking.bundlefile + " but got " + nam + "...");
		}
		else
		{
			Debug.LogError("implement this");
		}
	}

	[RPC]
	public void RequestBundleBytes(NetworkPlayer player, string nam)
	{
		if (Network.isServer)
		{
			Debug.Log("I am going to send some bundle bytes...");
			StartCoroutine(Co_RequestBundleBytes(player, nam));
		}
	}

	private IEnumerator Co_RequestBundleBytes(NetworkPlayer player, string nam)
	{
		Debug.LogError("implement this");
		yield return null;
		if (nam != Networking.bundlefile)
		{
			Debug.LogWarning("the client wants " + nam + " but my current bundle is " + Networking.bundlefile + "... sending mine anyway");
		}
		Debug.LogError("implement this");
	}
}
