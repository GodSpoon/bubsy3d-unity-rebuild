// Networking stubs for Unity 2022 compatibility
// Legacy UNet types stubbed out - multiplayer not supported in this rebuild

using UnityEngine;

#pragma warning disable CS0618, CS0619

namespace UnityEngine
{
    public enum ConnectionTesterStatus
    {
        Undetermined = 0,
        Testing = 1,
        FoundAvailable = 2,
        FoundNone = 3,
        Error = 4,
        NotImplemented = 5
    }

    public enum NetworkDisconnection
    {
        Disconnected = 0,
        Connecting = 1,
        Connected = 2
    }

    public class NetworkPlayer
    {
        public string ipAddress;
        public int port;
        public string externalIP;
        public int externalPort;

        public NetworkPlayer() { }
        public NetworkPlayer(string ip, int port)
        {
            this.ipAddress = ip;
            this.port = port;
            this.externalIP = "";
            this.externalPort = 0;
        }

        public override bool Equals(object obj)
        {
            if (obj is NetworkPlayer other)
                return this.ipAddress == other.ipAddress && this.port == other.port;
            return false;
        }

        public override int GetHashCode()
        {
            return (ipAddress + ":" + port).GetHashCode();
        }
    }

    public class HostData
    {
        public string gameName;
        public int playerCount;
        public int playerLimit;
        public string comment;
        public string passwordProtected;
        public string ip;
        public int port;
        public string[] connectedPlayers;

        public HostData()
        {
            gameName = "";
            playerCount = 0;
            playerLimit = 12;
            comment = "";
            passwordProtected = "";
            ip = "localhost";
            port = 7777;
            connectedPlayers = new string[0];
        }
    }

    public class NetworkMessageInfo
    {
        public NetworkPlayer sender { get; private set; }
        public float timestamp { get; private set; }
        public int channelId { get; private set; }

        public NetworkMessageInfo(NetworkPlayer sender, float timestamp, int channelId)
        {
            this.sender = sender;
            this.timestamp = timestamp;
            this.channelId = channelId;
        }
    }

    public class BitStream
    {
        private byte[] data;
        private int position;
        private int bitLength;

        public bool isWriting { get; private set; }
        public bool isReading { get; private set; }

        public BitStream() { data = new byte[1024]; position = 0; bitLength = 0; isWriting = false; isReading = false; }
        public BitStream(byte[] bytes) { data = bytes; position = 0; bitLength = bytes.Length * 8; isWriting = false; isReading = false; }

        public void Serialize(ref bool value) { value = false; }
        public void Serialize(ref byte value) { value = 0; }
        public void Serialize(ref sbyte value) { value = 0; }
        public void Serialize(ref char value) { value = '\0'; }
        public void Serialize(ref short value) { value = 0; }
        public void Serialize(ref ushort value) { value = 0; }
        public void Serialize(ref int value) { value = 0; }
        public void Serialize(ref uint value) { value = 0; }
        public void Serialize(ref long value) { value = 0; }
        public void Serialize(ref ulong value) { value = 0; }
        public void Serialize(ref float value) { value = 0f; }
        public void Serialize(ref double value) { value = 0.0; }
        public void Serialize(ref string value) { value = ""; }
        public void Serialize(ref Vector3 value) { value = Vector3.zero; }
        public void Serialize(ref Quaternion value) { value = Quaternion.identity; }

        public void Write(bool value) { isWriting = true; }
        public void Write(byte value) { isWriting = true; }
        public void Write(sbyte value) { isWriting = true; }
        public void Write(char value) { isWriting = true; }
        public void Write(short value) { isWriting = true; }
        public void Write(ushort value) { isWriting = true; }
        public void Write(int value) { isWriting = true; }
        public void Write(uint value) { isWriting = true; }
        public void Write(long value) { isWriting = true; }
        public void Write(ulong value) { isWriting = true; }
        public void Write(float value) { isWriting = true; }
        public void Write(double value) { isWriting = true; }
        public void Write(string value) { isWriting = true; }
        public void Write(Vector3 value) { isWriting = true; }
        public void Write(Quaternion value) { isWriting = true; }

        public bool ReadBool() { isReading = true; return false; }
        public byte ReadByte() { isReading = true; return 0; }
        public sbyte ReadSByte() { isReading = true; return 0; }
        public char ReadChar() { isReading = true; return '\0'; }
        public short ReadInt16() { isReading = true; return 0; }
        public ushort ReadUInt16() { isReading = true; return 0; }
        public int ReadInt32() { isReading = true; return 0; }
        public uint ReadUInt32() { isReading = true; return 0; }
        public long ReadInt64() { isReading = true; return 0; }
        public ulong ReadUInt64() { isReading = true; return 0; }
        public float ReadSingle() { isReading = true; return 0f; }
        public double ReadDouble() { isReading = true; return 0.0; }
        public string ReadString() { isReading = true; return ""; }
        public Vector3 ReadVector3() { isReading = true; return Vector3.zero; }
        public Quaternion ReadQuaternion() { isReading = true; return Quaternion.identity; }

        public void Close() { }
        public void Dispose() { }
    }

    [System.AttributeUsage(System.AttributeTargets.Method)]
    public class RPC : System.Attribute
    {
        public RPCMode mode;
        public RPC() { mode = RPCMode.All; }
    }

    public enum RPCMode
    {
        All = 0,
        Server = 1,
        Others = 2,
        OthersBuffered = 3,
        AllBuffered = 4,
        Owner = 5
    }

    public class NetworkView
    {
        public bool isMine { get { return true; } }
        public Component observed { get; set; }
        public int viewID { get; set; }
        public NetworkState stateSynchronization { get; set; }
        public NetworkPlayer owner { get { return new NetworkPlayer(); } }

        public NetworkView() { }
        public NetworkView(RPCMode mode) { }

        public void RPC(string functionName, RPCMode mode, params object[] args) { }
        public void RPC(string functionName, NetworkPlayer targetPlayer, params object[] args) { }
        public void SetStateSynchronization(NetworkState state) { stateSynchronization = state; }
    }

    public enum NetworkState
    {
        Off = 0,
        Uninitialized = 1,
        Synchronized = 2,
        Authority = 3
    }

    public static class Network
    {
        public static NetworkPlayer player { get { return new NetworkPlayer("localhost", 0); } }
        public static int connections { get { return 0; } }
        public static int peerType { get { return 0; } }
        public static string sendRate { get; set; }
        public static string updateRate { get; set; }
        public static bool isClient { get { return false; } }
        public static bool isServer { get { return false; } }
        public static double time { get { return 0.0; } }

        public static void InitializeSecurity() { }
        public static void InitializeMasterServer() { }
        public static void Connect(string IP, int port) { }
        public static void Disconnect() { }
        public static void Destroy(GameObject obj) { }
        public static void DestroyPlayerObjects(NetworkPlayer player) { }
        public static HostData[] GetHostList() { return new HostData[0]; }
        public static bool TestConnection() { return true; }
        public static ConnectionTesterStatus TestConnectionNat() { return ConnectionTesterStatus.Undetermined; }
        public static void CreateHost(string name, int players) { }
        public static void AcceptConnection() { }
        public static void CloseConnection(NetworkPlayer player, bool kick) { }
        public static void GetAveragePing(NetworkPlayer player) { }
        public static int GetLastPing(NetworkPlayer player) { return 0; }
    }

    public class WWW
    {
        public string error { get { return null; } }
        public bool isDone { get { return true; } }
        public float progress { get { return 1f; } }
        public byte[] bytes { get { return new byte[0]; } }
        public string text { get { return ""; } }
        public Texture2D texture { get { return null; } }
        public AssetBundle assetBundle { get { return null; } }

        public WWW(string url) { }
        public static WWW LoadFromCacheOrDownload(string url, int version) { return new WWW(url); }
        public static WWW LoadFromCacheOrDownload(string url, int version, uint crc) { return new WWW(url); }
        public void Dispose() { }

        public static implicit operator bool(WWW w) { return false; }
    }

    public class AssetBundle { }

    public static class MasterServer
    {
        public static void PollHostList() { }
        public static void RequestHostList(string gameTypeName) { }
        public static void RegisterHost(string gameTypeName, string gameName) { }
        public static void UnregisterHost() { }
        public static string ipAddress { get; set; }
        public static int port { get; set; }
    }
}
