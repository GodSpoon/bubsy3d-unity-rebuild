using UnityEngine;
public class OBB
{
	public Vector3 point;

	public Vector3 up;

	public Vector3 right;

	public Vector3 forward;

	public Vector3 scale;

	public Vector3 e => scale;

	public Vector3[] u => new Vector3[3] { right, up, forward };

	public OBB(Vector3 point_INPUT, Quaternion quaternion, Vector3 scale_INPUT)
	{
		point = point_INPUT;
		right = quaternion * Vector3.right;
		up = quaternion * Vector3.up;
		forward = quaternion * Vector3.forward;
		scale = scale_INPUT;
	}

	public OBB(Matrix4x4 input)
	{
		point = new Vector3(input[0, 3], input[1, 3], input[2, 3]);
		right = new Vector3(input[0, 0], input[1, 0], input[2, 0]);
		up = new Vector3(input[0, 1], input[1, 1], input[2, 1]);
		forward = new Vector3(input[0, 2], input[1, 2], input[2, 2]);
		scale = new Vector3(right.magnitude, up.magnitude, forward.magnitude);
		right = right.normalized;
		up = up.normalized;
		forward = forward.normalized;
	}

	public OBB(Bounds meshBounds, Transform transform)
	{
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		Debug.Log(transform.position);
		point = position;
		right = rotation * Vector3.right;
		up = rotation * Vector3.up;
		forward = rotation * Vector3.forward;
		scale = transform.localScale * 0.5f;
	}

	public Quaternion GetQuaternion()
	{
		return Quaternion.LookRotation(up, forward);
	}

	public Matrix4x4 GetMatrix()
	{
		Matrix4x4 result = default(Matrix4x4);
		Vector3 vector = right * scale.x;
		Vector3 vector2 = up * scale.y;
		Vector3 vector3 = forward * scale.z;
		result.SetColumn(0, new Vector4(vector.x, vector.y, vector.z, 0f));
		result.SetColumn(1, new Vector4(vector2.x, vector2.y, vector2.z, 0f));
		result.SetColumn(2, new Vector4(vector3.x, vector3.y, vector3.z, 0f));
		result.SetColumn(3, new Vector4(point.x, point.y, point.z, 1f));
		return result;
	}

	public Vector3[] GetEdgePoints()
	{
		return new Vector3[8]
		{
			point + right * scale.x + up * scale.y + forward * scale.z,
			point + right * scale.x + up * scale.y + forward * (0f - scale.z),
			point + right * scale.x + up * (0f - scale.y) + forward * scale.z,
			point + right * scale.x + up * (0f - scale.y) + forward * (0f - scale.z),
			point + right * (0f - scale.x) + up * scale.y + forward * scale.z,
			point + right * (0f - scale.x) + up * scale.y + forward * (0f - scale.z),
			point + right * (0f - scale.x) + up * (0f - scale.y) + forward * scale.z,
			point + right * (0f - scale.x) + up * (0f - scale.y) + forward * (0f - scale.z)
		};
	}

	public Vector3[] GetTriangles()
	{
		return new Vector3[12]
		{
			new Vector3(0f, 2f, 3f),
			new Vector3(0f, 3f, 1f),
			new Vector3(2f, 6f, 7f),
			new Vector3(2f, 7f, 3f),
			new Vector3(4f, 0f, 1f),
			new Vector3(4f, 1f, 5f),
			new Vector3(1f, 3f, 7f),
			new Vector3(1f, 7f, 5f),
			new Vector3(4f, 6f, 2f),
			new Vector3(4f, 2f, 0f),
			new Vector3(5f, 7f, 6f),
			new Vector3(5f, 6f, 4f)
		};
	}

	public static bool Contains(Vector3 point, OBB b)
	{
		Debug.DrawLine(b.point, b.point + Vector3.up, Color.yellow);
		Vector3 lhs = point - b.point;
		return Mathf.Abs(Vector3.Dot(lhs, b.u[0])) <= b.scale[0] && Mathf.Abs(Vector3.Dot(lhs, b.u[1])) <= b.scale[1] && Mathf.Abs(Vector3.Dot(lhs, b.u[2])) <= b.scale[2];
	}

	public static void ClosestPointOnOBB(Vector3 p, OBB b, out Vector3 q)
	{
		Vector3 lhs = p - b.point;
		q = b.point;
		for (int i = 0; i < 3; i++)
		{
			float num = Vector3.Dot(lhs, b.u[i]);
			if (num > b.e[i])
			{
				num = b.e[i];
			}
			if (num < 0f - b.e[i])
			{
				num = b.e[i];
			}
			q += num * b.u[i];
		}
	}

	public static bool TestOBBOBB(OBB a, OBB b)
	{
		float[,] array = new float[4, 4];
		float[,] array2 = new float[4, 4];
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				array[i, j] = Vector3.Dot(a.u[i], b.u[j]);
			}
		}
		Vector3 lhs = b.point - a.point;
		lhs = new Vector3(Vector3.Dot(lhs, a.u[0]), Vector3.Dot(lhs, a.u[1]), Vector3.Dot(lhs, a.u[2]));
		for (int k = 0; k < 3; k++)
		{
			for (int l = 0; l < 3; l++)
			{
				array2[k, l] = Mathf.Abs(array[k, l]) + Mathf.Epsilon;
			}
		}
		float num;
		float num2;
		for (int m = 0; m < 3; m++)
		{
			num = a.e[m];
			num2 = b.e[0] * array2[m, 0] + b.e[1] * array2[m, 1] + b.e[2] * array2[m, 2];
			if (Mathf.Abs(lhs[m]) > num + num2)
			{
				return false;
			}
		}
		for (int n = 0; n < 3; n++)
		{
			num = a.e[0] * array2[0, n] + a.e[1] * array2[1, n] + a.e[2] * array2[2, n];
			num2 = b.e[n];
			if (Mathf.Abs(lhs[0] * array[0, n] + lhs[1] * array[1, n] + lhs[2] * array[2, n]) > num + num2)
			{
				return false;
			}
		}
		num = a.e[1] * array2[2, 0] + a.e[2] * array2[1, 0];
		num2 = b.e[1] * array2[0, 2] + b.e[2] * array2[0, 1];
		if (Mathf.Abs(lhs[2] * array[1, 0] - lhs[1] * array[2, 0]) > num + num2)
		{
			return false;
		}
		num = a.e[1] * array2[2, 1] + a.e[2] * array2[1, 1];
		num2 = b.e[0] * array2[0, 2] + b.e[2] * array2[0, 0];
		if (Mathf.Abs(lhs[2] * array[1, 1] - lhs[1] * array[2, 1]) > num + num2)
		{
			return false;
		}
		num = a.e[1] * array2[2, 2] + a.e[2] * array2[1, 2];
		num2 = b.e[0] * array2[0, 1] + b.e[1] * array2[0, 0];
		if (Mathf.Abs(lhs[2] * array[1, 2] - lhs[1] * array[2, 2]) > num + num2)
		{
			return false;
		}
		num = a.e[0] * array2[2, 0] + a.e[2] * array2[0, 0];
		num2 = b.e[1] * array2[1, 2] + b.e[2] * array2[1, 1];
		if (Mathf.Abs(lhs[0] * array[2, 0] - lhs[2] * array[0, 0]) > num + num2)
		{
			return false;
		}
		num = a.e[0] * array2[2, 1] + a.e[2] * array2[0, 1];
		num2 = b.e[0] * array2[1, 2] + b.e[2] * array2[1, 0];
		if (Mathf.Abs(lhs[0] * array[2, 1] - lhs[2] * array[0, 1]) > num + num2)
		{
			return false;
		}
		num = a.e[0] * array2[2, 2] + a.e[2] * array2[0, 2];
		num2 = b.e[0] * array2[1, 1] + b.e[1] * array2[1, 0];
		if (Mathf.Abs(lhs[0] * array[2, 2] - lhs[2] * array[0, 2]) > num + num2)
		{
			return false;
		}
		num = a.e[0] * array2[1, 0] + a.e[1] * array2[0, 0];
		num2 = b.e[1] * array2[2, 2] + b.e[2] * array2[2, 1];
		if (Mathf.Abs(lhs[1] * array[0, 0] - lhs[0] * array[1, 0]) > num + num2)
		{
			return false;
		}
		num = a.e[0] * array2[1, 1] + a.e[1] * array2[0, 1];
		num2 = b.e[0] * array2[2, 2] + b.e[2] * array2[2, 0];
		if (Mathf.Abs(lhs[1] * array[0, 1] - lhs[0] * array[1, 1]) > num + num2)
		{
			return false;
		}
		num = a.e[0] * array2[1, 2] + a.e[1] * array2[0, 2];
		num2 = b.e[0] * array2[2, 1] + b.e[1] * array2[2, 0];
		if (Mathf.Abs(lhs[1] * array[0, 2] - lhs[0] * array[1, 2]) > num + num2)
		{
			return false;
		}
		return true;
	}
}
