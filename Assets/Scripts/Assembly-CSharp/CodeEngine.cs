using UnityEngine;
using System;
using System.Reflection;

	public static class CodeEngine
	{
		public enum ActionType
		{
			None,
			SetField,
			SetFieldTrue,
			ToggleField,
			OpenUrl,
			OpenYoutube,
			ReturnText
		}

		public class CodeAction
		{
			public ActionType _Type { get; set; }

			public string _TargetClass { get; set; }

			public string _TargetProperty { get; set; }

			public string _Value { get; set; }
		}

		private static object GetValue(FieldInfo fieldInfo, PropertyInfo propInfo, object obj = null)
		{
			if (fieldInfo != null)
			{
				return fieldInfo.GetValue(obj);
			}
			return propInfo.GetValue(obj, null);
		}

		private static void SetValue(FieldInfo fieldInfo, PropertyInfo propInfo, object value, object obj = null)
		{
			if (fieldInfo != null)
			{
				fieldInfo.SetValue(obj, value);
			}
			else
			{
				propInfo.SetValue(obj, value, null);
			}
		}

		private static Type GetType(FieldInfo fieldInfo, PropertyInfo propInfo)
		{
			return (fieldInfo == null) ? propInfo.PropertyType : fieldInfo.FieldType;
		}

		public static object ExecuteCodeAction(CodeAction action)
		{
			string value = action._Value;
			ActionType type = action._Type;
			switch (type)
			{
			case ActionType.ReturnText:
				return value;
			case ActionType.OpenUrl:
				Application.OpenURL(value);
				return null;
			default:
			{
				Type type2 = Type.GetType(action._TargetClass);
				BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public;
				FieldInfo field = type2.GetField(action._TargetProperty, bindingAttr);
				PropertyInfo propInfo = null;
				if (field == null)
				{
					propInfo = type2.GetProperty(action._TargetProperty, bindingAttr);
				}
				Type type3 = GetType(field, propInfo);
				object obj = null;
				if (type.EqualsAny(ActionType.SetField))
				{
					obj = ParseValue(value, type3);
				}
				if (type == ActionType.SetFieldTrue)
				{
					obj = true;
				}
				if (type.EqualsAny(ActionType.ToggleField))
				{
					object value2 = GetValue(field, propInfo);
					obj = !(bool)value2;
				}
				if (obj != null)
				{
					SetValue(field, propInfo, obj);
				}
				else
				{
					Debug.LogError("i dont know what to do with " + type);
				}
				return null;
			}
			}
		}

		private static object ParseValue(string input, Type type)
		{
			if (type == typeof(string))
			{
				return input;
			}
			if (type == typeof(bool))
			{
				return bool.Parse(input);
			}
			if (type == typeof(float))
			{
				return float.Parse(input);
			}
			if (type == typeof(int))
			{
				return int.Parse(input);
			}
			if (typeof(Enum).IsAssignableFrom(type))
			{
				return Enum.Parse(type, input);
			}
			Debug.LogError("dont know what to do with type: " + type);
			return null;
		}
	}
