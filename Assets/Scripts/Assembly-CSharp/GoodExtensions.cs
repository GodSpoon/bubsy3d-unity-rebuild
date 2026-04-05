using UnityEngine;
	public static class GoodExtensions
	{
		public static bool EqualsAny<T>(this T t, params T[] check)
		{
			for (int i = 0; i < check.Length; i++)
			{
				if (t.Equals(check[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static string EmptyIfNull(this string str)
		{
			return (str != null) ? str : string.Empty;
		}

		public static string[] Halve(this string str)
		{
			int num = str.Length / 2;
			return new string[2]
			{
				str.Substring(0, num),
				str.Substring(num, str.Length - num)
			};
		}
	}
