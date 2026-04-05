using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;
public class CollectionUI : MonoBehaviour
{
	[Serializable]
	public class ItemInfo
	{
		[HideInInspector]
		public string name;

		public GameObject displayObj;

		public TextMesh textMesh;

		[HideInInspector]
		public int currentAmount;

		public int maxAmount;
	}

	public static CollectionUI instance;

	public GameObject deathPrefab;

	public GameObject spawnPrefab;

	private static Dictionary<string, ItemInfo> itemDic = new Dictionary<string, ItemInfo>();

	public ItemInfo[] collectables;

	public string ghostLevelString = string.Empty;

	public TextMesh ghostLevelText;

	private const string ghostLevelFormat = "Ghost Level {0}";

	private float startTime;

	private bool runTimer = true;

	private float timerTime;

	private string textFormat = "{0}/{1}";

	private bool Init()
	{
		if ((bool)instance)
		{
			if (instance != this)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			return false;
		}
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		Setup();
		return true;
	}

	private void OnEnable()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnDisable()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		int levelInd = scene.buildIndex;
		MonoBehaviour.print("here");
		if (scene.name == "credits" && VarShare.timerMode)
		{
			runTimer = false;
		}
		if (!Init())
		{
		}
		int num = PlayerPrefs.GetInt("ghostLevel", 0);
		if (ghostLevelText != null)
		{
			if (VarShare.currentMode == BubsyMode.ghost)
			{
				ghostLevelString = $"Ghost Level {num}";
				ghostLevelText.gameObject.SetActive(value: true);
				ghostLevelText.text = ghostLevelString;
				MonoBehaviour.print("setting ghost level " + num);
				runTimer = false;
			}
			else if (VarShare.timerMode)
			{
				ghostLevelString = string.Empty;
				ghostLevelText.gameObject.SetActive(value: true);
			}
			else
			{
				ghostLevelString = string.Empty;
				ghostLevelText.gameObject.SetActive(value: false);
				ghostLevelText.text = ghostLevelString;
			}
			if (VarShare.timerMode)
			{
				ghostLevelText.transform.localScale *= 1.1f;
			}
		}
	}

	private void Setup()
	{
		startTime = Time.realtimeSinceStartup;
		ItemInfo[] array = collectables;
		foreach (ItemInfo itemInfo in array)
		{
			if ((bool)itemInfo.displayObj)
			{
				itemDic.Add(itemInfo.displayObj.name, itemInfo);
				if (itemInfo.textMesh == null)
				{
					itemInfo.textMesh = itemInfo.displayObj.transform.GetChild(0).GetComponent<TextMesh>();
				}
			}
		}
		UpdateUI();
	}

	private void Update()
	{
		if (VarShare.currentMode != BubsyMode.ghost && VarShare.timerMode)
		{
			if (runTimer)
			{
				timerTime = Time.realtimeSinceStartup - startTime;
				ghostLevelText.color = new Color(1f, timerTime % 6f / 6f, timerTime % 11f / 11f, 1f);
				ghostLevelText.text = timerTime.ToString();
			}
			else
			{
				ghostLevelText.text = timerTime.ToString();
				ghostLevelText.GetComponent<Renderer>().enabled = Mathf.Repeat(Time.time, 0.5f) < 0.4f;
			}
		}
	}

	public void UpdateUI()
	{
		ItemInfo[] array = collectables;
		foreach (ItemInfo itemInfo in array)
		{
			string text = string.Format(textFormat, itemInfo.currentAmount.ToString(), itemInfo.maxAmount.ToString());
			itemInfo.textMesh.text = text;
		}
	}

	public static ItemInfo GetItemInfo(string id)
	{
		return itemDic[id];
	}

	public static void OnCollect(string id)
	{
		ItemInfo itemInfo = GetItemInfo(id);
		itemInfo.currentAmount++;
		if ((bool)itemInfo.displayObj.GetComponent<Rigidbody>())
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			onUnitSphere.y = Mathf.Abs(onUnitSphere.y);
			onUnitSphere.y = Mathf.Max(onUnitSphere.y, 0.5f);
			itemInfo.displayObj.GetComponent<Rigidbody>().velocity = Vector3.up * (4f + (float)itemInfo.currentAmount / 2f);
			itemInfo.displayObj.GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.insideUnitSphere * 400f);
		}
		instance.UpdateUI();
	}

	private void OnApplicationQuit()
	{
		if ((bool)GameObject.Find("bubsy"))
		{
			Vector3 position = GameObject.Find("bubsy").transform.position;
		}
		else
		{
			Vector3 position = Camera.main.transform.position;
		}
	}
}
