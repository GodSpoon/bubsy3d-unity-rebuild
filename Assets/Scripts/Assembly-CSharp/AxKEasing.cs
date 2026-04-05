using UnityEngine;
using System;
using System.Collections;

public static class AxKEasing
{
	public enum EaseType
	{
		EaseInQuad,
		EaseOutQuad,
		EaseInOutQuad,
		EaseInCubic,
		EaseOutCubic,
		EaseInOutCubic,
		EaseInQuart,
		EaseOutQuart,
		EaseInOutQuart,
		EaseInQuint,
		EaseOutQuint,
		EaseInOutQuint,
		EaseInSine,
		EaseOutSine,
		EaseInOutSine,
		EaseInExpo,
		EaseOutExpo,
		EaseInOutExpo,
		EaseInCirc,
		EaseOutCirc,
		EaseInOutCirc,
		Linear,
		Spring,
		EaseInBounce,
		EaseOutBounce,
		EaseInOutBounce,
		EaseInBack,
		EaseOutBack,
		EaseInOutBack,
		EaseInElastic,
		EaseOutElastic,
		EaseInOutElastic
	}

	private static MonoBehaviour _instance;

	public static MonoBehaviour Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("EasingInstance").AddComponent<MonoBehaviour>();
				UnityEngine.Object.DontDestroyOnLoad(_instance);
			}
			return _instance;
		}
	}

	public static Vector3 Ease(Vector3 start, Vector3 finish, float time)
	{
		Vector3 vector = finish - start;
		return start + vector * time;
	}

	public static Quaternion Ease(Quaternion start, Quaternion finish, float time)
	{
		return Quaternion.SlerpUnclamped(start, finish, time);
	}

	public static float Linear(float start, float end, float value)
	{
		return start + (end - start) * value;
	}

	public static float Clerp(float start, float end, float value)
	{
		float num = 0f;
		float num2 = 360f;
		float num3 = Mathf.Abs((num2 - num) / 2f);
		float num4 = 0f;
		float num5 = 0f;
		if (end - start < 0f - num3)
		{
			num5 = (num2 - start + end) * value;
			return start + num5;
		}
		if (end - start > num3)
		{
			num5 = (0f - (num2 - end + start)) * value;
			return start + num5;
		}
		return start + (end - start) * value;
	}

	public static float Spring(float start, float end, float value)
	{
		value = Mathf.Clamp01(value);
		value = (Mathf.Sin(value * (float)Math.PI * (0.2f + 2.5f * value * value * value)) * Mathf.Pow(1f - value, 2.2f) + value) * (1f + 1.2f * (1f - value));
		return start + (end - start) * value;
	}

	public static float EaseInQuad(float start, float end, float value)
	{
		end -= start;
		return end * value * value + start;
	}

	public static float EaseOutQuad(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * value * (value - 2f) + start;
	}

	public static float EaseInOutQuad(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value + start;
		}
		value -= 1f;
		return (0f - end) / 2f * (value * (value - 2f) - 1f) + start;
	}

	public static float EaseInCubic(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value + start;
	}

	public static float EaseOutCubic(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * (value * value * value + 1f) + start;
	}

	public static float EaseInOutCubic(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value + start;
		}
		value -= 2f;
		return end / 2f * (value * value * value + 2f) + start;
	}

	public static float EaseInQuart(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value * value + start;
	}

	public static float EaseOutQuart(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return (0f - end) * (value * value * value * value - 1f) + start;
	}

	public static float EaseInOutQuart(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value * value + start;
		}
		value -= 2f;
		return (0f - end) / 2f * (value * value * value * value - 2f) + start;
	}

	public static float EaseInQuint(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value * value * value + start;
	}

	public static float EaseOutQuint(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * (value * value * value * value * value + 1f) + start;
	}

	public static float EaseInOutQuint(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value * value * value + start;
		}
		value -= 2f;
		return end / 2f * (value * value * value * value * value + 2f) + start;
	}

	public static float EaseInSine(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * Mathf.Cos(value / 1f * ((float)Math.PI / 2f)) + end + start;
	}

	public static float EaseOutSine(float start, float end, float value)
	{
		end -= start;
		return end * Mathf.Sin(value / 1f * ((float)Math.PI / 2f)) + start;
	}

	public static float EaseInOutSine(float start, float end, float value)
	{
		end -= start;
		return (0f - end) / 2f * (Mathf.Cos((float)Math.PI * value / 1f) - 1f) + start;
	}

	public static float EaseInExpo(float start, float end, float value)
	{
		end -= start;
		return end * Mathf.Pow(2f, 10f * (value / 1f - 1f)) + start;
	}

	public static float EaseOutExpo(float start, float end, float value)
	{
		end -= start;
		return end * (0f - Mathf.Pow(2f, -10f * value / 1f) + 1f) + start;
	}

	public static float EaseInOutExpo(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}
		value -= 1f;
		return end / 2f * (0f - Mathf.Pow(2f, -10f * value) + 2f) + start;
	}

	public static float EaseInCirc(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * (Mathf.Sqrt(1f - value * value) - 1f) + start;
	}

	public static float EaseOutCirc(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * Mathf.Sqrt(1f - value * value) + start;
	}

	public static float EaseInOutCirc(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return (0f - end) / 2f * (Mathf.Sqrt(1f - value * value) - 1f) + start;
		}
		value -= 2f;
		return end / 2f * (Mathf.Sqrt(1f - value * value) + 1f) + start;
	}

	public static float EaseInBounce(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		return end - EaseOutBounce(0f, end, num - value) + start;
	}

	public static float EaseOutBounce(float start, float end, float value)
	{
		value /= 1f;
		end -= start;
		if (value < 0.36363637f)
		{
			return end * (7.5625f * value * value) + start;
		}
		if (value < 0.72727275f)
		{
			value -= 0.54545456f;
			return end * (7.5625f * value * value + 0.75f) + start;
		}
		if ((double)value < 0.9090909090909091)
		{
			value -= 0.8181818f;
			return end * (7.5625f * value * value + 0.9375f) + start;
		}
		value -= 21f / 22f;
		return end * (7.5625f * value * value + 63f / 64f) + start;
	}

	public static float EaseInOutBounce(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		if (value < num / 2f)
		{
			return EaseInBounce(0f, end, value * 2f) * 0.5f + start;
		}
		return EaseOutBounce(0f, end, value * 2f - num) * 0.5f + end * 0.5f + start;
	}

	public static float EaseInBack(float start, float end, float value)
	{
		end -= start;
		value /= 1f;
		float num = 1.70158f;
		return end * value * value * ((num + 1f) * value - num) + start;
	}

	public static float EaseOutBack(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value = value / 1f - 1f;
		return end * (value * value * ((num + 1f) * value + num) + 1f) + start;
	}

	public static float EaseInOutBack(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value /= 0.5f;
		if (value < 1f)
		{
			num *= 1.525f;
			return end / 2f * (value * value * ((num + 1f) * value - num)) + start;
		}
		value -= 2f;
		num *= 1.525f;
		return end / 2f * (value * value * ((num + 1f) * value + num) + 2f) + start;
	}

	public static float Punch(float amplitude, float value)
	{
		float num = 9f;
		if (value == 0f)
		{
			return 0f;
		}
		if (value == 1f)
		{
			return 0f;
		}
		float num2 = 0.3f;
		num = num2 / ((float)Math.PI * 2f) * Mathf.Asin(0f);
		return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num) * ((float)Math.PI * 2f) / num2);
	}

	public static float EaseInElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		return 0f - num4 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) + start;
	}

	public static float EaseOutElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		return num4 * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) + end + start;
	}

	public static float EaseInOutElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num / 2f) == 2f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		if (value < 1f)
		{
			return -0.5f * (num4 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2)) + start;
		}
		return num4 * Mathf.Pow(2f, -10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) * 0.5f + end + start;
	}

	public static float Evaluate(this EaseType easeType, float t)
	{
		return Ease(0f, 1f, t, easeType);
	}

	public static float Evaluate(this EaseType easeType, float start, float end, float t)
	{
		return Ease(start, end, t, easeType);
	}

	public static float Ease(float start, float end, float t, EaseType easeType)
	{
		Func<float, float, float, float> func = GetEasingFunction(easeType) ?? new Func<float, float, float, float>(Linear);
		return func(start, end, t);
	}

	public static Func<float, float, float, float> GetEasingFunction(EaseType easeType)
	{
		return easeType switch
		{
			EaseType.EaseInQuad => EaseInQuad, 
			EaseType.EaseOutQuad => EaseOutQuad, 
			EaseType.EaseInOutQuad => EaseInOutQuad, 
			EaseType.EaseInCubic => EaseInCubic, 
			EaseType.EaseOutCubic => EaseOutCubic, 
			EaseType.EaseInOutCubic => EaseInOutCubic, 
			EaseType.EaseInQuart => EaseInQuart, 
			EaseType.EaseOutQuart => EaseOutQuart, 
			EaseType.EaseInOutQuart => EaseInOutQuart, 
			EaseType.EaseInQuint => EaseInQuint, 
			EaseType.EaseOutQuint => EaseOutQuint, 
			EaseType.EaseInOutQuint => EaseInOutQuint, 
			EaseType.EaseInSine => EaseInSine, 
			EaseType.EaseOutSine => EaseOutSine, 
			EaseType.EaseInOutSine => EaseInOutSine, 
			EaseType.EaseInExpo => EaseInExpo, 
			EaseType.EaseOutExpo => EaseOutExpo, 
			EaseType.EaseInOutExpo => EaseInOutExpo, 
			EaseType.EaseInCirc => EaseInCirc, 
			EaseType.EaseOutCirc => EaseOutCirc, 
			EaseType.EaseInOutCirc => EaseInOutCirc, 
			EaseType.Linear => Linear, 
			EaseType.Spring => Spring, 
			EaseType.EaseInBounce => EaseInBounce, 
			EaseType.EaseOutBounce => EaseOutBounce, 
			EaseType.EaseInOutBounce => EaseInOutBounce, 
			EaseType.EaseInBack => EaseInBack, 
			EaseType.EaseOutBack => EaseOutBack, 
			EaseType.EaseInOutBack => EaseInOutBack, 
			EaseType.EaseInElastic => EaseInElastic, 
			EaseType.EaseOutElastic => EaseOutElastic, 
			EaseType.EaseInOutElastic => EaseInOutElastic, 
			_ => null, 
		};
	}

	public static Coroutine EaseLocalRotationFrom(this Transform target, Quaternion start, float length, EaseType easeType, Action onComplete = null)
	{
		return target.EaseLocalRotation(start, target.localRotation, length, easeType, onComplete);
	}

	public static Coroutine EaseLocalRotationTo(this Transform target, Quaternion end, float length, EaseType easeType, Action onComplete = null)
	{
		return target.EaseLocalRotation(target.localRotation, end, length, easeType, onComplete);
	}

	public static Coroutine EaseLocalRotation(this Transform target, Quaternion start, Quaternion end, float length, EaseType easeType, Action onComplete = null)
	{
		return target.GetEasingMono().RunEase(start, end, length, easeType, delegate(Quaternion rotation)
		{
			target.localRotation = rotation;
		}, onComplete);
	}

	public static Coroutine EaseVolumeFrom(this AudioSource source, float start, float length, EaseType easeType, Action onComplete = null)
	{
		return source.EaseVolume(start, source.volume, length, easeType, onComplete);
	}

	public static Coroutine EaseVolumeTo(this AudioSource source, float end, float length, EaseType easeType, Action onComplete = null)
	{
		return source.EaseVolume(source.volume, end, length, easeType, onComplete);
	}

	public static Coroutine EaseVolume(this AudioSource source, float start, float end, float length, EaseType easeType, Action onComplete = null)
	{
		return source.GetEasingMono().RunEase(start, end, length, easeType, delegate(float amount)
		{
			source.volume = amount;
		}, onComplete);
	}

	public static Coroutine EasePositionFrom(this Transform target, Vector3 start, float length, EaseType easeType, Action onComplete = null)
	{
		return target.EasePosition(start, target.position, length, easeType, onComplete);
	}

	public static Coroutine EasePositionTo(this Transform target, Vector3 end, float length, EaseType easeType, Action onComplete = null)
	{
		return target.EasePosition(target.position, end, length, easeType, onComplete);
	}

	public static Coroutine EasePosition(this Transform target, Vector3 start, Vector3 end, float length, EaseType easeType, Action onComplete = null)
	{
		return target.GetEasingMono().RunEase(start, end, length, easeType, delegate(Vector3 position)
		{
			target.position = position;
		}, onComplete);
	}

	public static Coroutine EaseLocalPositionFrom(this Transform target, Vector3 start, float length, EaseType easeType, Action onComplete = null)
	{
		return target.EaseLocalPosition(start, target.localPosition, length, easeType, onComplete);
	}

	public static Coroutine EaseLocalPositionTo(this Transform target, Vector3 end, float length, EaseType easeType, Action onComplete = null)
	{
		return target.EaseLocalPosition(target.localPosition, end, length, easeType, onComplete);
	}

	public static Coroutine EaseLocalPosition(this Transform target, Vector3 start, Vector3 end, float length, EaseType easeType, Action onComplete = null)
	{
		return target.GetEasingMono().RunEase(start, end, length, easeType, delegate(Vector3 position)
		{
			target.localPosition = position;
		}, onComplete);
	}

	public static Coroutine EaseLocalScaleFrom(this Transform target, Vector3 start, float length, EaseType easeType, Action onComplete = null)
	{
		return target.EaseLocalScale(start, target.localScale, length, easeType, onComplete);
	}

	public static Coroutine EaseLocalScaleTo(this Transform target, Vector3 end, float length, EaseType easeType, Action onComplete = null)
	{
		return target.EaseLocalScale(target.localScale, end, length, easeType, onComplete);
	}

	public static Coroutine EaseLocalScale(this Transform target, Vector3 start, Vector3 end, float length, EaseType easeType, Action onComplete = null)
	{
		return target.GetEasingMono().RunEase(start, end, length, easeType, delegate(Vector3 scale)
		{
			target.localScale = scale;
		}, onComplete);
	}

	public static Coroutine RunEase(this MonoBehaviour mono, Quaternion start, Quaternion end, float length, EaseType easeType, Action<Quaternion> easeApplyAction, Action onComplete = null)
	{
		return mono.RunEase(start, end, length, Ease, easeType, easeApplyAction, onComplete);
	}

	public static Coroutine RunEase(this MonoBehaviour mono, Vector3 start, Vector3 end, float length, EaseType easeType, Action<Vector3> easeApplyAction, Action onComplete = null)
	{
		return mono.RunEase(start, end, length, Ease, easeType, easeApplyAction, onComplete);
	}

	public static Coroutine RunEase(this MonoBehaviour mono, float start, float end, float length, EaseType easeType, Action<float> easeApplyAction, Action onComplete = null)
	{
		return mono.RunEase(start, end, length, Linear, easeType, easeApplyAction, onComplete);
	}

	public static Coroutine RunEase<T>(this MonoBehaviour mono, T start, T end, float length, Func<T, T, float, T> lerpFunc, EaseType easeType, Action<T> easeApplyAction, Action onComplete = null)
	{
		return mono.StartCoroutine(Co_RunEase(start, end, length, lerpFunc, GetEasingFunction(easeType), easeApplyAction, onComplete));
	}

	public static IEnumerator Co_RunEase<T>(T start, T end, float length, Func<T, T, float, T> lerpFunc, Func<float, float, float, float> easeFunc, Action<T> easeApplyAction, Action onComplete = null)
	{
		float t = 0f;
		easeApplyAction(start);
		yield return null;
		for (t += Time.deltaTime; t < length; t += Time.deltaTime)
		{
			float tempT = easeFunc(0f, 1f, t / length);
			easeApplyAction(lerpFunc(start, end, tempT));
			yield return null;
		}
		easeApplyAction(end);
		onComplete?.Invoke();
	}

	public static void StopEase(this Component component, Coroutine coroutine)
	{
		component.GetEasingMono().StopCoroutine(coroutine);
	}

	public static void StopEase(this MonoBehaviour mono, Coroutine coroutine)
	{
		mono.StopCoroutine(coroutine);
	}

	public static AxKEaseHelper GetEasingMono(this Component comp)
	{
		return comp.gameObject.GetEasingMono();
	}

	public static AxKEaseHelper GetEasingMono(this GameObject gobj)
	{
		return gobj.AddMissingComponent<AxKEaseHelper>();
	}

	public static T AddMissingComponent<T>(this GameObject gobj) where T : Component
	{
		T component = gobj.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		return gobj.AddComponent<T>();
	}
}
