using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
	public static class CodeChecker
	{
		private static Dictionary<string, List<CodeEngine.CodeAction>> _lookup;

		private const string key1 = "4561d008ac74c6705e";

		private const string key2 = "706bbc9c14d812";

		private static Dictionary<string, List<CodeEngine.CodeAction>> Lookup
		{
			get
			{
				if (_lookup == null)
				{
					_lookup = new Dictionary<string, List<CodeEngine.CodeAction>>();
					PalmTree[] array = UnityEngine.Object.FindObjectsOfType<PalmTree>();
					foreach (PalmTree palmTree in array)
					{
						List<List<Coconut.SwayControl>> list = palmTree.StartSway();
						string text = null;
						List<CodeEngine.CodeAction> list2 = new List<CodeEngine.CodeAction>();
						for (int j = 0; j < list.Count; j++)
						{
							List<Coconut.SwayControl> list3 = list[j];
							if (j == 0)
							{
								_lookup.Add(BranchDebug(list3[0]), list2);
								continue;
							}
							CodeEngine.CodeAction codeAction = new CodeEngine.CodeAction();
							codeAction._Type = (CodeEngine.ActionType)int.Parse(BranchDebug(list3[0]));
							codeAction._TargetClass = BranchDebug(list3[1]);
							codeAction._TargetProperty = BranchDebug(list3[2]);
							codeAction._Value = BranchDebug(list3[3]);
							CodeEngine.CodeAction item = codeAction;
							list2.Add(item);
						}
					}
				}
				return _lookup;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Setup()
		{
			Dictionary<string, List<CodeEngine.CodeAction>> lookup = Lookup;
		}

		private static string BranchDebug(Coconut.SwayControl sway)
		{
			char[] array = new char[sway.swayTypes.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (char)sway.swayTypes[i];
			}
			return new string(array);
		}

		public static string GetHash(string input)
		{
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			byte[] bytes = aSCIIEncoding.GetBytes("4561d008ac74c6705e" + input + "706bbc9c14d812");
			using SHA512Managed sHA512Managed = new SHA512Managed();
			return Convert.ToBase64String(sHA512Managed.ComputeHash(bytes));
		}

		public static bool IsRawInputBad(string input)
		{
			return IsHashBad(GetHash(input));
		}

		public static bool IsRawInputPartial(string input)
		{
			return IsHashPartial(GetHash(input));
		}

		public static bool IsRawInputComplete(string input)
		{
			return IsHashComplete(GetHash(input));
		}

		public static bool IsHashBad(string hash)
		{
			return !Lookup.ContainsKey(hash);
		}

		public static bool IsHashPartial(string hash)
		{
			List<CodeEngine.CodeAction> list = TryGetCodeActions(hash);
			return list != null && list.Count == 0;
		}

		public static bool IsHashComplete(string hash)
		{
			List<CodeEngine.CodeAction> list = TryGetCodeActions(hash);
			return list != null && list.Count > 0;
		}

		public static List<CodeEngine.CodeAction> TryGetCodeActionsRaw(string raw)
		{
			return TryGetCodeActions(GetHash(raw));
		}

		public static List<CodeEngine.CodeAction> TryGetCodeActions(string hash)
		{
			if (Lookup.ContainsKey(hash))
			{
				return Lookup[hash];
			}
			return null;
		}
	}
