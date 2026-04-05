using UnityEngine;
using System.Collections.Generic;

public class VarShare : MonoBehaviour
{
	private static VarShare _instance;

	public static string animName;

	private static Animation _playerAnim;

	private static Transform _playerTrans;

	private static Color _shirtColor;

	private static bool modeSet = false;

	public BubsyMode _currentMode;

	private static BubsyMode s_currentMode = BubsyMode.bubsy;

	private static Dictionary<BubsyMode, GameObject> modePrefabDic = new Dictionary<BubsyMode, GameObject>();

	public static bool bigMode = false;

	public static bool tinyMode = false;

	public static bool pancakeMode = false;

	public static bool microMode = false;

	public static bool strawMode = false;

	public static bool nanoMode = false;

	public static bool japanMode = false;

	public static bool wendyMode = false;

	public static bool bigHeadMode = false;

	public static bool backwardsMode = false;

	public static bool timerMode = false;

	public static bool ghostDadMode = false;

	public static bool gunMode = false;

	public static bool roguelikeMode = false;

	public static bool elasticBubsy = false;

	public static bool iceMode = false;

	public static bool isoBubsy = false;

	public static int multiBubs = 0;

	public static bool spinCycle = false;

	public static bool weightyPickups = false;

	public static float microWorldTime;

	public static bool funFacts = false;

	public static VarShare instance
	{
		get
		{
			if (!_instance)
			{
				_instance = UnityEngine.Object.FindObjectOfType(typeof(VarShare)) as VarShare;
			}
			return _instance;
		}
	}

	public static Animation playerAnim
	{
		get
		{
			if (!_playerAnim)
			{
				_playerAnim = playerTrans.Find("bubsy_idle").GetComponent<Animation>();
			}
			return _playerAnim;
		}
	}

	public static Transform playerTrans
	{
		get
		{
			if (!_playerTrans)
			{
				_playerTrans = GameObject.FindGameObjectWithTag("Player").transform;
			}
			return _playerTrans;
		}
	}

	public static Color shirtColor => _shirtColor;

	public static BubsyMode currentMode
	{
		get
		{
			return s_currentMode;
		}
		set
		{
			s_currentMode = value;
			modeSet = true;
		}
	}

	private void Awake()
	{
		if (!modeSet)
		{
			modeSet = true;
			currentMode = _currentMode;
			_shirtColor = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value, 1f);
		}
	}

	public static GameObject GetPrefab(BubsyMode mode)
	{
		if (modePrefabDic.ContainsKey(mode))
		{
			return modePrefabDic[mode];
		}
		modePrefabDic.Add(mode, Resources.Load(mode.ToString() + "_mode") as GameObject);
		return modePrefabDic[mode];
	}

	public static Transform FindTransform(Transform parent, string nam)
	{
		if (parent.name == nam)
		{
			return parent;
		}
		Transform[] componentsInChildren = parent.GetComponentsInChildren<Transform>();
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if (transform.name == nam)
			{
				return transform;
			}
		}
		return null;
	}
}
