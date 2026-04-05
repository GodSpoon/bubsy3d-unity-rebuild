using UnityEngine;
public class Loader : MonoBehaviour
{
	public enum LoadType
	{
		Normal,
		Epilogue
	}

	private bool loading;

	private static int version = 144;

	private string debugString = "waiting";

	private bool doGhost;

	public TextMesh textMesh;

	public Transform bubHead;

	public Transform buffer;

	private bool focused;

	private void Awake()
	{
		if (Application.isEditor)
		{
		}
		Application.runInBackground = true;
	}

	private void Update()
	{
		if (!loading)
		{
			FollowMouseAnim();
			if (Input.GetKeyDown(KeyCode.Return))
			{
				DoLoad(LoadType.Normal);
			}
		}
	}

	private void FollowMouseAnim()
	{
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition + Vector3.forward * 0.5f);
		Debug.DrawLine(buffer.position, vector);
		buffer.LookAt(vector, Vector3.up);
	}

	private static string GetSceneNameForLoad(LoadType loadType)
	{
		if (loadType == LoadType.Normal || loadType != LoadType.Epilogue)
		{
			return "bubsyland";
		}
		return "TextCard01";
	}

	public void DoLoad(LoadType loadType)
	{
		string sceneNameForLoad = GetSceneNameForLoad(loadType);
		SceneManager.LoadScene(sceneNameForLoad);
	}

	private IEnumerator Co_Load(string url, bool force)
	{
		WWW web = ((!force) ? WWW.LoadFromCacheOrDownload(url, version) : new WWW(url));
		Vector3 headEul = bubHead.localEulerAngles;
		while (!web.isDone)
		{
			float t = web.progress * 360f;
			headEul.x = t;
			bubHead.localEulerAngles = headEul;
			string txt = "Downloading...";
			textMesh.text = txt;
			textMesh.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.PingPong(Time.time * 90f, 40f) - 20f);
			yield return null;
		}
		textMesh.text = "Downloading...";
		debugString = "done downloading";
		AssetBundle bundle = web.assetBundle;
		Loader loader = this;
		loader.debugString = loader.debugString + "\nassetbundle: " + bundle;
		AsyncOperation asynchOp = SceneManager.LoadSceneAsync("bubsyland");
		debugString += "\nloading level async";
		while (!asynchOp.isDone)
		{
			float t2 = asynchOp.progress * 360f;
			headEul.y = t2;
			bubHead.localEulerAngles = headEul;
			string txt2 = "Loading...";
			textMesh.text = txt2;
			textMesh.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.PingPong(Time.time * 90f, 40f) - 20f);
			yield return null;
		}
		textMesh.text = "Loading...";
	}
}
