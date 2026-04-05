using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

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

	// Co_Load is stubbed - downloadable asset bundles were never used in the original game
	private IEnumerator Co_Load(string url, bool force)
	{
		yield break;
	}
}
