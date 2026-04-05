using UnityEngine;
using System.Collections.Generic;
public class DarkBubsyBarn : MonoBehaviour
{
	public GameObject darkBubsyPrefab;

	public float spawnTime = 0.1f;

	public Transform[] spawnLocations;

	public Transform enemy;

	private WeaponManager m_weap;

	private float runTime;

	private float m_spawnTimer;

	private List<DarkBubsy> m_darkBubsys;

	private void Start()
	{
		m_darkBubsys = new List<DarkBubsy>();
	}

	private void Update()
	{
		if (m_weap == null)
		{
			m_weap = UnityEngine.Object.FindObjectOfType<WeaponManager>();
		}
		m_spawnTimer += Time.deltaTime;
		runTime += Time.deltaTime;
		if (m_spawnTimer > spawnTime)
		{
			m_spawnTimer = 0f;
			GameObject gameObject = UnityEngine.Object.Instantiate(darkBubsyPrefab);
			gameObject.SetActive(value: true);
			gameObject.transform.position = spawnLocations[UnityEngine.Random.Range(0, spawnLocations.Length)].position + Vector3.up * 0.5f;
			gameObject.transform.localScale = gameObject.transform.localScale + Vector3.one * UnityEngine.Random.Range(runTime * 0.005f, runTime * 0.01f) * ((UnityEngine.Random.Range(0, 40) < 39) ? 1f : 5f);
			m_darkBubsys.Add(gameObject.GetComponent<DarkBubsy>());
			gameObject.GetComponent<DarkBubsy>().barn = this;
			gameObject.GetComponent<DarkBubsy>().weap = m_weap;
		}
	}

	public Vector3 FindTarget(Vector3 sourcePoint, Vector3 currentPos, float flex)
	{
		Vector3 normalized = (currentPos - sourcePoint).normalized;
		float num = flex;
		int num2 = -1;
		for (int i = 0; i < m_darkBubsys.Count; i++)
		{
			float num3 = GetDistPointToLine(sourcePoint, normalized, m_darkBubsys[i].transform.position);
			if (num3 < num)
			{
				Vector3 lhs = Vector3.Normalize(m_darkBubsys[i].transform.position - sourcePoint);
				if (Vector3.Dot(lhs, normalized) <= 0.6f)
				{
					num3 = flex + 1f;
				}
			}
			if (num3 < num)
			{
				num = num3;
				num2 = i;
			}
		}
		if (num2 >= 0)
		{
			return m_darkBubsys[num2].transform.position;
		}
		return currentPos;
	}

	private float GetDistPointToLine(Vector3 origin, Vector3 direction, Vector3 point)
	{
		Vector3 vector = origin - point;
		return (vector - Vector3.Dot(vector, direction) * direction).magnitude;
	}

	public void Remove(DarkBubsy bubsToRemove)
	{
		m_darkBubsys.Remove(bubsToRemove);
	}
}
