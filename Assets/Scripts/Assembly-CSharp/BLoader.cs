using UnityEngine;
public class BLoader : MonoBehaviour
{
	private static int version = 144;

	private static BLoader _instance;

	private static Dictionary<string, string> bundleUrls = new Dictionary<string, string>();

	private static Dictionary<string, bool> loadedBundles = new Dictionary<string, bool>();

	public static BLoader instance
	{
		get
		{
			if (!_instance)
			{
				_instance = new GameObject("BLoader").AddComponent<BLoader>();
			}
			return _instance;
		}
	}

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		bundleUrls.Add("de_dust", string.Empty);
		bundleUrls.Add("hell", "https://googledrive.com/host/0B7eWHlriN3d9OFRWV0FmUHJxOE0/content.unity3d");
	}

	private static void LoadScene(string sceneName)
	{
		string url = bundleUrls[sceneName];
		instance.StartCoroutine(instance.Co_LoadBundle(url, sceneName));
	}

	private IEnumerator Co_LoadBundle(string url, string sceneName)
	{
		if (!loadedBundles.ContainsKey(sceneName))
		{
			yield return StartCoroutine(Co_DownloadBundle(url, force: false));
		}
		yield return StartCoroutine(Co_LoadScene(sceneName));
		yield return null;
	}

	private IEnumerator Co_DownloadBundle(string url, bool force)
	{
		loadedBundles.Add(url, value: false);
		WWW web = ((!force) ? WWW.LoadFromCacheOrDownload(url, version) : new WWW(url));
		while (!web.isDone)
		{
			yield return null;
		}
		if (web.error == null)
		{
			Debug.Log(web.error);
			DialogBox.Show("Oops! " + web.error, 10f, VarShare.playerTrans);
			loadedBundles.Remove(url);
		}
		else
		{
			loadedBundles[url] = true;
		}
	}

	private IEnumerator Co_LoadScene(string sceneName)
	{
		AsyncOperation asynchOp = SceneManager.LoadSceneAsync(sceneName);
		while (!asynchOp.isDone)
		{
			yield return null;
		}
		Debug.Log("done");
	}
}
