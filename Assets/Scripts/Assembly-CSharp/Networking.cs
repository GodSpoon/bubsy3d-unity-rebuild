using UnityEngine;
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

	private Rect icon_list_rect = new Rect(200f, 8f, 360f, 48f);

	private Rect normal_icon_rect = new Rect(0f, 220f, 404f, 60f);

	private static float new_message_timer = 0f;

	private bool draw_chat_log = true;

	private string chat_input = string.Empty;

	private static Vector2 chat_scroll = Vector2.zero;

	private bool drawbundles;

	private string bundleURL = string.Empty;

	private bool drawscenes;

	public static string bundlefile = string.Empty;

	private string[] scenelist = new string[4] { "bubsyland", "museum", "coffinride", "hell" };

	public static string currentscenename = string.Empty;

	private bool drawsettings;

	private static int max_chat_log_size = 48;

	public static List<string> chat_log = new List<string>();

	public Transform player_tran => VarShare.playerTrans;

	public Animation player_anim => VarShare.playerAnim;

	public static AudioClip piz_clip => instance._piz_clip;

	public static NetPlayer my_net_player
	{
		get
		{
			if (Network.isClient)
			{
				return instance.client_net;
			}
			if (Network.isServer)
			{
				return instance.host_net;
			}
			return null;
		}
	}

	public static Networking instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindObjectOfType(typeof(Networking)) as Networking;
			}
			return _instance;
		}
	}

	public NetPlayer player_prefab
	{
		get
		{
			if (_player_prefab == null)
			{
				_player_prefab = Resources.Load("NetPlayer", typeof(NetPlayer)) as NetPlayer;
			}
			return _player_prefab;
		}
	}

	private void Awake()
	{
		currentscenename = Application.loadedLevelName;
		if (Application.loadedLevelName == "testbatch")
		{
			batchMode = true;
		}
		Application.runInBackground = true;
		if (instance != this || Disabled)
		{
			if (!string.IsNullOrEmpty(bundlefile))
			{
				Debug.Log("here...");
				if (!(my_net_player != null))
				{
				}
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	private void Start()
	{
		GUI.backgroundColor = new Color(0.5f, 0.5f, 1f);
		LoadLastServer();
		if (!Custom)
		{
			GetServerList();
		}
		if (chat_icon_dic.Count == 0)
		{
			Texture2D[] array = chat_icons;
			foreach (Texture2D texture2D in array)
			{
				chat_icon_dic.Add(texture2D.name, texture2D);
			}
		}
		string[] array2 = new string[0];
		if (!Application.isWebPlayer)
		{
			array2 = Environment.GetCommandLineArgs();
		}
		if (array2.Length > 1)
		{
			string[] array3 = array2;
			foreach (string text in array3)
			{
				if (text.StartsWith("ip="))
				{
					ip_address = text.Replace("ip=", string.Empty);
				}
				if (text.StartsWith("port="))
				{
					port = text.Replace("port=", string.Empty);
				}
			}
		}
		StartCoroutine(TestConnection());
		if (batchMode)
		{
			if (Application.isEditor)
			{
				Debug.Log("batch mode...");
			}
			Invoke("StartServer", 0.5f);
			Debug.Log("starting server in .5s ...");
		}
		else if (auto)
		{
			InvokeRepeating("AutoServer", 1f + UnityEngine.Random.value * 3f, 4f);
		}
	}

	private void AutoServer()
	{
		if (!ranTest || Network.isClient)
		{
			return;
		}
		if (Network.isServer)
		{
			if (Network.connections.Length >= 1)
			{
				noConnections = 0;
				return;
			}
			noConnections++;
			if (noConnections < 3)
			{
				return;
			}
			MonoBehaviour.print("no connections.. trying other servers");
		}
		serverdats = MasterServer.PollHostList();
		bool flag = false;
		for (int i = 0; i < serverdats.Length; i++)
		{
			if (serverdats[i].connectedPlayers >= serverdats[i].playerLimit - 1 || serverdats[i].passwordProtected)
			{
				continue;
			}
			string text = string.Empty;
			string[] ip = serverdats[i].ip;
			foreach (string text2 in ip)
			{
				string text3 = text;
				text = text3 + text2 + ":" + serverdats[i].port + " ";
			}
			if (!connectAttempts.ContainsKey(text))
			{
				connectAttempts.Add(text, 1);
			}
			else
			{
				connectAttempts[text]++;
				if (connectAttempts[text] > 2)
				{
					MonoBehaviour.print("skipping " + text);
					continue;
				}
			}
			if (Network.isServer)
			{
				Disconnect();
			}
			Network.Connect(serverdats[i], password);
			flag = true;
			break;
		}
		if (!Network.isServer && !flag && canRunServer)
		{
			StartServer();
		}
	}

	private void LoadLastServer()
	{
		string value = PlayerPrefs.GetString("prev_server_ip", string.Empty);
		if (!string.IsNullOrEmpty(value))
		{
			ip_address = value;
		}
		string value2 = PlayerPrefs.GetString("prev_server_port", string.Empty);
		if (!string.IsNullOrEmpty(value2))
		{
			port = value2;
		}
		string value3 = PlayerPrefs.GetString("prev_server_name", string.Empty);
		if (!string.IsNullOrEmpty(value3))
		{
			server_name = value3;
		}
	}

	private void SaveCurrentServer()
	{
		PlayerPrefs.SetString("prev_server_ip", ip_address);
		PlayerPrefs.SetString("prev_server_port", port);
		PlayerPrefs.SetString("prev_server_name", server_name);
	}

	private IEnumerator TestConnection()
	{
		canRunServer = true;
		use_NAT = true;
		ranTest = true;
		yield break;
	}

	private bool ConnectionTestLoop()
	{
		switch (connectTest)
		{
		case ConnectionTesterStatus.Undetermined:
			connectTest = Network.TestConnection();
			connectTestMessage = "testing network...";
			return true;
		case ConnectionTesterStatus.Error:
			connectTestMessage = "error...!";
			break;
		case ConnectionTesterStatus.PublicIPIsConnectable:
			connectTestMessage = "directly connectable!";
			canRunServer = true;
			use_NAT = false;
			break;
		case ConnectionTesterStatus.PublicIPPortBlocked:
			connectTestMessage = "NAT testing...";
			connectTest = Network.TestConnectionNAT();
			return true;
		case ConnectionTesterStatus.PublicIPNoServerStarted:
			connectTestMessage = "public ip, but no server!";
			canRunServer = true;
			break;
		case ConnectionTesterStatus.LimitedNATPunchthroughPortRestricted:
			connectTestMessage = "limited NAT, port restricted!";
			use_NAT = true;
			canRunServer = true;
			break;
		case ConnectionTesterStatus.LimitedNATPunchthroughSymmetric:
			connectTestMessage = "limited NAT, don't run a server!";
			use_NAT = true;
			canRunServer = false;
			break;
		case ConnectionTesterStatus.NATpunchthroughFullCone:
		case ConnectionTesterStatus.NATpunchthroughAddressRestrictedCone:
			connectTestMessage = "great NAT!";
			use_NAT = true;
			canRunServer = true;
			break;
		default:
			connectTestMessage = "? " + connectTest;
			break;
		}
		return false;
	}

	private void OnGUI()
	{
		if (Custom && !Network.isServer && !Network.isClient)
		{
			NoneGUI();
		}
		if ((VarShare.currentMode == BubsyMode.ghost || IsDev()) && (Network.isServer || Network.isClient))
		{
			DrawChatGUI();
		}
	}

	private void OnConnectedToServer()
	{
		if (Application.isEditor)
		{
			Debug.Log("connected to server...");
		}
		client_net = Network.Instantiate(player_prefab, player_tran.position, player_tran.rotation, 0) as NetPlayer;
		client_net.name = "client obj";
	}

	private void OnDisconnectedFromServer(NetworkDisconnection info)
	{
		Debug.Log("Disconnected from server: " + info);
		if ((bool)client_net)
		{
			UnityEngine.Object.Destroy(client_net.gameObject);
		}
		CleanUpNetObjs();
	}

	private void OnPlayerDisconnected(NetworkPlayer player)
	{
		if (Application.isEditor)
		{
			Debug.Log("Player disconnected");
		}
		Network.RemoveRPCs(player);
		Network.DestroyPlayerObjects(player);
		if (netplayer_dic.ContainsKey(player))
		{
			netplayer_dic.Remove(player);
		}
	}

	public void Disconnect()
	{
		if (Network.isServer)
		{
			NetworkPlayer[] connections = Network.connections;
			foreach (NetworkPlayer networkPlayer in connections)
			{
				if (Application.isEditor)
				{
					Debug.Log("cleaning up after " + networkPlayer);
				}
				Network.RemoveRPCs(networkPlayer);
				Network.DestroyPlayerObjects(networkPlayer);
			}
			if (Application.isEditor)
			{
				Debug.Log("cleaning up after host :)");
			}
			Network.RemoveRPCs(Network.player);
			Network.DestroyPlayerObjects(Network.player);
			if (!Custom)
			{
				MasterServer.UnregisterHost();
			}
			Network.Disconnect();
		}
		else if (Network.isClient)
		{
			Network.Disconnect();
		}
		CleanUpNetObjs();
	}

	private void CleanUpNetObjs()
	{
		netplayer_dic.Clear();
		chat_log.Clear();
	}

	private string MakeServerComment()
	{
		return MakeServerComment(Application.loadedLevelName, bundlefile);
	}

	private string MakeServerComment(string scenename, string bundnam)
	{
		string arg = ":^)";
		if (Application.isWebPlayer)
		{
			return string.Format("{0} ({1})", arg, "web dude B^)");
		}
		if (batchMode)
		{
			return string.Format("{0} ({1})", arg, "dedicated");
		}
		if (my_net_player != null && my_net_player.userName != null)
		{
			return $"{arg} ({my_net_player.userName})";
		}
		return string.Format("{0} ({1})", arg, "cool!! good server <:O)");
	}

	private void StartServer()
	{
		string comment = MakeServerComment();
		Network.incomingPassword = password;
		if (!int.TryParse(port, out var result))
		{
			Debug.LogWarning("could not parse port '" + port + "' as int");
			result = 7777;
			port = result.ToString();
		}
		if (!int.TryParse(max_players, out var result2))
		{
			Debug.LogWarning("could not parse max players '" + max_players + "' as int");
			result2 = 8;
			max_players = result2.ToString();
		}
		if (!batchMode)
		{
			result2--;
		}
		if (result2 < 0)
		{
			result2 = 0;
			max_players = 1.ToString();
		}
		Network.InitializeServer(result2, result, use_NAT);
		if (!Custom)
		{
			MasterServer.RegisterHost(mastergameid, server_name, comment);
		}
		if (host_net == null)
		{
			if (!batchMode)
			{
				host_net = Network.Instantiate(player_prefab, player_tran.position, player_tran.rotation, 0) as NetPlayer;
				host_net.name = "host obj";
			}
			else
			{
				host_net = Network.Instantiate(player_prefab, Vector3.zero, Quaternion.identity, 0) as NetPlayer;
				host_net.name = "host obj";
			}
		}
	}

	private void GetServerList()
	{
		MasterServer.RequestHostList(mastergameid);
	}

	private void Update()
	{
		serverdats = MasterServer.PollHostList();
		if (new_message_timer > 0f)
		{
			new_message_timer -= Time.deltaTime;
		}
		if (!batchMode && (Network.isClient || Network.isServer))
		{
			int num = -1;
			Vector2 zero = Vector2.zero;
			if (zero.magnitude == 0f)
			{
				dpad_ready = true;
			}
			else if (dpad_ready)
			{
				num = ((zero.x > 0f) ? ((zero.y > 0f) ? 1 : ((zero.y < 0f) ? 7 : 0)) : ((zero.x < 0f) ? ((zero.y > 0f) ? 3 : ((!(zero.y < 0f)) ? 4 : 5)) : ((!(zero.y > 0f)) ? 6 : 2)));
			}
			if (num != -1)
			{
				my_net_player.DoAddIcon(chat_icons[num].name);
				dpad_ready = false;
			}
		}
	}

	private void NoneGUI()
	{
		DrawSettings();
		GUILayout.BeginVertical("Box");
		GUILayout.BeginHorizontal();
		GUILayout.Label("ip");
		ip_address = GUILayout.TextField(ip_address);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("port");
		port = GUILayout.TextField(port);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Join server..."))
		{
			if (!int.TryParse(port, out var result))
			{
				Debug.LogWarning("could not parse port '" + port + "' as int");
				result = 7777;
				port = result.ToString();
			}
			SaveCurrentServer();
			Network.Connect(ip_address, result, password);
		}
		if (GUILayout.Button("Start server..."))
		{
			StartServer();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
	}

	private void DrawChatGUI()
	{
		if (draw_chat_log)
		{
			chat_log_rect.width = normal_chat_rect.width;
			chat_log_rect.height = normal_chat_rect.height;
		}
		else
		{
			chat_log_rect.width = small_chat_rect.width;
			chat_log_rect.height = small_chat_rect.height;
		}
		chat_log_rect.x = 0f;
		chat_log_rect.y = (float)Screen.height - chat_log_rect.height;
		Color backgroundColor = GUI.backgroundColor;
		if (new_message_timer > 0f)
		{
			GUI.backgroundColor = Color.Lerp(backgroundColor, Color.blue, new_message_timer);
		}
		else
		{
			GUI.backgroundColor = backgroundColor;
		}
		GUI.Window(0, chat_log_rect, DrawChatLogWindow, "Ghost Chat!");
		GUI.backgroundColor = backgroundColor;
	}

	private void DrawChatIconList(int id)
	{
		show_icon_list = GUI.Toggle(toggrect, show_icon_list, string.Empty);
		if (!show_icon_list)
		{
			GUI.DragWindow();
			return;
		}
		float num = 32f;
		GUILayout.BeginHorizontal();
		foreach (string key in chat_icon_dic.Keys)
		{
			if (GUILayout.Button(chat_icon_dic[key], GUILayout.Height(num), GUILayout.Width(num)) && (bool)my_net_player)
			{
				my_net_player.DoAddIcon(key);
			}
		}
		if (!batchMode && IsDev())
		{
			GUILayout.BeginVertical();
			if ((bool)critter_prefab && GUILayout.Button("C"))
			{
				Network.Instantiate(critter_prefab, player_tran.position + player_tran.up, player_tran.rotation, 1);
				SendChatMessageRaw($"A Critter was unleashed by {my_net_player.userName}!");
			}
			if (Application.loadedLevelName != "Loader 5" && GUILayout.Button("H"))
			{
				SendChatMessageRaw($"{my_net_player.userName} summoned some hawks!");
			}
			GUILayout.EndVertical();
		}
		GUILayout.EndHorizontal();
		GUI.DragWindow();
	}

	private void DrawChatLogWindow(int id)
	{
		draw_chat_log = GUI.Toggle(toggrect, draw_chat_log, string.Empty);
		if (!draw_chat_log)
		{
			GUI.DragWindow();
			return;
		}
		GUI.SetNextControlName("chatlog");
		chat_scroll = GUILayout.BeginScrollView(chat_scroll);
		foreach (string item in chat_log)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label(item);
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
		}
		GUILayout.EndScrollView();
		if (Event.current.type == EventType.KeyDown && Event.current.character == '\n' && !string.IsNullOrEmpty(chat_input))
		{
			if ((bool)my_net_player)
			{
				my_net_player.DoChatMessage(chat_input);
			}
			chat_input = string.Empty;
		}
		chat_input = GUILayout.TextField(chat_input);
		GUI.DragWindow();
	}

	private void DrawSceneList()
	{
		if (currentscenename == "test")
		{
			return;
		}
		GUILayout.BeginVertical("Box");
		drawscenes = GUILayout.Toggle(drawscenes, "scenes");
		if (!drawscenes)
		{
			GUILayout.EndVertical();
			return;
		}
		string text = currentscenename;
		string[] array = scenelist;
		foreach (string text2 in array)
		{
			GUILayout.BeginHorizontal();
			if (GUILayout.Button(text2) && !batchMode)
			{
				SceneManager.LoadScene(text2);
			}
			if (GUILayout.Button("all"))
			{
				currentscenename = text2;
				if ((bool)my_net_player)
				{
					my_net_player.DoSceneCommand(text2);
				}
				else if (!batchMode)
				{
					SceneManager.LoadScene(text2);
				}
			}
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
	}

	private void DrawSettings()
	{
		if (drawsettings)
		{
			GUILayout.BeginVertical("Box");
			if (!string.IsNullOrEmpty(connectTestMessage))
			{
				GUILayout.Label(connectTestMessage);
			}
			use_NAT = GUILayout.Toggle(use_NAT, "Use NAT? (don't touch!)");
			GUILayout.EndVertical();
		}
	}

	public static void AddChatMessage(string message)
	{
		new_message_timer = 1f;
		chat_log.Add(message);
		if (chat_log.Count > max_chat_log_size)
		{
			chat_log.RemoveAt(0);
		}
		chat_scroll.y = float.PositiveInfinity;
	}

	public void SendChatMessageRaw(string message)
	{
		if ((bool)my_net_player)
		{
			my_net_player.DoChatMessageRaw(message);
		}
	}

	public void SendChatMessage(string message)
	{
		if ((bool)my_net_player)
		{
			my_net_player.DoChatMessage(message);
		}
	}

	public static void AddNetPlayer(NetworkPlayer networkplayer, NetPlayer netplayer)
	{
		if (!netplayer_dic.ContainsKey(networkplayer))
		{
			netplayer_dic.Add(networkplayer, netplayer);
		}
		else
		{
			netplayer_dic[networkplayer] = netplayer;
		}
	}

	public static void RemoveNetPlayer(NetworkPlayer networkplayer)
	{
		if (netplayer_dic.ContainsKey(networkplayer))
		{
			netplayer_dic.Remove(networkplayer);
		}
	}

	public static bool IsDev()
	{
		return false;
	}
}
