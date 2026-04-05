using UnityEngine;
public class WeaponManager : MonoBehaviour
{
	public RPGGun rpg;

	public UziGun uzi;

	private int m_killCount;

	private float minTimer;

	private bool rpgMode;

	private void Start()
	{
	}

	private void Update()
	{
		minTimer += Time.deltaTime;
	}

	public void MarkKill(int killType)
	{
		m_killCount++;
		if (rpgMode && killType == 1)
		{
			minTimer = 0f;
			m_killCount = 0;
			rpgMode = false;
		}
		if (m_killCount > 4 && minTimer > 2f)
		{
			rpgMode = true;
		}
		rpg.dontShoot = !rpgMode;
		uzi.dontShoot = rpgMode;
	}
}
