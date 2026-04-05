// OBSOLETE: Unity 2018.2 removed legacy networking. Multiplayer stubs only.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

#pragma warning disable CS0618, CS0619

// Stub - legacy UNet removed in Unity 2018.2. Multiplayer not supported.
public class Networking : MonoBehaviour
{
	public string ip_address = "localhost";
	public string port = "7777";
	public string server_name = "bubsy";
	public string password = string.Empty;
	public string max_players = "12";
	private bool use_NAT = true;
	public Texture2D iconTex;
	private static readonly string mastergameid = "xbubsy3dLACMAx";
	public AudioClip _piz_clip;
	public NetPlayer host_net;
	public NetPlayer client_net;
	private static Networking _instance;
	private NetPlayer _player_prefab;
	public static Dictionary<NetworkPlayer, NetPlayer> netplayer_dic = new Dictionary<NetworkPlayer, NetPlayer>();
	private Transform camTarget;
	public static bool batchMode = false;
	public bool auto;
	public bool canRunServer;
	public Dictionary<string, int> connectAttempts = new Dictionary<string, int>();
	public static bool Disabled = false;
	public static bool Custom = false;
	private bool ranTest;
	private int noConnections;
	private string connectTestMessage = string.Empty;
	private ConnectionTesterStatus connectTest = ConnectionTesterStatus.Undetermined;
	public bool showgui = true;
	private bool dpad_ready = true;
	private HostData[] serverdats = new HostData[0];
	public static Dictionary<string, Texture2D> chat_icon_dic = new Dictionary<string, Texture2D>();
	public Texture2D[] chat_icons = new Texture2D[0];
	private Rect toggrect = new Rect(2f, 0f, 16f, 16f);
	private Rect normal_chat_rect = new Rect(0f, 300f, 360f, 180f);
	private Rect small_chat_rect = new Rect(0f, 300f, 120f, 48f);
	private Rect chat_log_rect = new Rect(200f, 80f, 360f, 180f);
	public GameObject critter_prefab;
	private bool show_icon_list = true;

	// Additional members referenced by NetPlayer
	public static string currentscenename = "";
	public static string bundlefile = "";
	public Transform player_tran;
	public Animation player_anim;

	public static Networking instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("Networking").AddComponent<Networking>();
			}
			return _instance;
		}
	}

	public virtual void Awake()
	{
		_instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public virtual void OnDestroy()
	{
		if (_instance == this)
		{
			_instance = null;
		}
	}

	// All network methods are stubs - UNet removed
	public static void Init() { }
	public static void Shutdown() { }
	public static bool TestConnection() { return true; }
	public static ConnectionTesterStatus TestConnectionNat() { return ConnectionTesterStatus.Undetermined; }
	public static void CreateServer() { }
	public static void Connect(string ip, int port) { }
	public static void Disconnect() { }
	public static HostData[] GetHostList() { return new HostData[0]; }
	public static void ClearHostList() { }
	public static NetworkPlayer GetClientPlayer() { return new NetworkPlayer(); }

	// Methods referenced by NetPlayer
	public static void RemoveNetPlayer(NetworkPlayer player) { }
	public static void AddNetPlayer(NetworkPlayer player, NetPlayer netPlayer) { }
	public static void AddChatMessage(string senderName, string message) { }
	public static void AddChatMessage(string message) { }
}
