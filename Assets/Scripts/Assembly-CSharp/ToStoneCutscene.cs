using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class ToStoneCutscene : MonoBehaviour
{
	public Transform gameplayBubsy;

	public Transform regularBubsy;

	public Transform regularBubsyMark;

	public Transform stoneBubsy;

	public Transform offscreenChat;

	public GameObject[] stones;

	public Rigidbody[] stonesR;

	public Camera cam01;

	public Transform cam02;

	public Transform cam03;

	public Transform cam06;

	public Transform cam07;

	public Transform fightBubsy;

	public Transform finalBubsy;

	public Transform finalBubsyFakePos;

	public Renderer fadeToWhite;

	public Transform flyMarkPosBehindBubsy;

	private float timeTillFight = 24f;

	private bool FightCountingDown;

	public GameObject makeBubsyControl;

	public AudioClip bubsIntrupts;

	public AudioClip gunCok;

	public Transform cam04;

	public Transform cam05;

	public Transform adultBubsyFlyIn;

	public Transform adultBubsyFlyInMark;

	public AudioSource cheer;

	public Transform[] mirrorBubsyTalkPoints;

	public bool running;

	private bool m_started;

	private float m_timer;

	private float m_regBubsyWalksToStoneTime;

	private Vector3 m_regBubsyStartPos;

	private Quaternion m_regBubsyStartRot;

	public AudioSource boysAreBack;

	public AudioSource sting;

	public AudioSource glass;

	public AudioSource bosa;

	public Transform shatterPoint;

	public Transform shatteredGlass;

	public Transform normalGlass;

	public GameObject uzi;

	public GameObject rpg;

	public GameObject katanana;

	public GameObject darkbubsy;

	private bool m_sendGibsToReform;

	public AudioClip breakSound;

	public AudioClip shine;

	public AudioClip rockBuildSound;

	public UziGun zuzi2;

	public KatanaGun zkatana2;

	private Camera main;

	public Renderer fadeToBlack;

	public Transform mirrorBubsies;

	public GameObject col;

	private float songTimer;

	private bool killShake;

	private Quaternion m_cameraShakeRotation;

	private Vector3 m_cameraShakePosition;

	private float m_cameraShakeFrequency;

	private float m_cameraShakeAmplitude;

	private float m_cameraShakeTime;

	public void GoTime()
	{
		running = true;
	}

	private void Awake()
	{
		for (int i = 0; i < stones.Length; i++)
		{
			stones[i].SetActive(value: false);
		}
		for (int j = 0; j < stonesR.Length; j++)
		{
			stonesR[j].isKinematic = true;
		}
		cam01.gameObject.SetActive(value: false);
		regularBubsy.gameObject.SetActive(value: false);
		stoneBubsy.gameObject.SetActive(value: false);
		adultBubsyFlyIn.gameObject.SetActive(value: false);
		for (int k = 0; k < stones.Length; k++)
		{
			for (int l = 0; l < stones.Length; l++)
			{
				if (k != l && stones[k].name == stones[l].name)
				{
					MonoBehaviour.print(stones[k]);
				}
			}
		}
	}

	private void Update()
	{
		if (running)
		{
			if (!m_started)
			{
				StartCoroutine(AxKUpdate());
				m_started = true;
			}
			if (FightCountingDown)
			{
				timeTillFight -= Time.deltaTime;
				songTimer += Time.deltaTime;
			}
			main = Camera.main;
			UpdateCameraShake();
			Vector3 cameraShakePosition = m_cameraShakePosition;
			cameraShakePosition[0] *= -1f;
			cameraShakePosition[1] *= -1f;
			Matrix4x4 matrix4x = Matrix4x4.TRS(cameraShakePosition, m_cameraShakeRotation, new Vector3(1f, 1f, -1f));
			main.worldToCameraMatrix = matrix4x * main.transform.worldToLocalMatrix;
			m_timer += Time.deltaTime;
		}
	}

	private void FixedUpdate()
	{
		if (m_sendGibsToReform)
		{
			for (int i = 0; i < stonesR.Length; i++)
			{
				stonesR[i].useGravity = false;
				stonesR[i].AddForce((finalBubsy.position + Vector3.up - stonesR[i].transform.position).normalized * 6f);
				stonesR[i].AddRelativeTorque(Vector3.right * 6f);
				stonesR[i].drag = 0.5f;
			}
		}
	}

	public float Remap(float value, float from1, float to1, float from2, float to2)
	{
		return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
	}

	private IEnumerator AxKUpdate()
	{
		main = Camera.main;
		UnityEngine.Object.FindObjectOfType<CamCam>().enabled = false;
		main.gameObject.GetComponent<AudioListener>().enabled = true;
		gameplayBubsy.gameObject.SetActive(value: false);
		main.transform.position = cam01.transform.position;
		main.transform.rotation = cam01.transform.rotation;
		main.fieldOfView = cam01.fieldOfView;
		regularBubsy.gameObject.SetActive(value: true);
		m_regBubsyStartPos = regularBubsy.position;
		m_regBubsyStartRot = regularBubsy.rotation;
		while (m_regBubsyWalksToStoneTime < 1f)
		{
			m_regBubsyWalksToStoneTime += Time.deltaTime * 0.65f;
			regularBubsy.position = Vector3.Lerp(m_regBubsyStartPos, regularBubsyMark.position, m_regBubsyWalksToStoneTime * 2f);
			regularBubsy.rotation = Quaternion.Lerp(m_regBubsyStartRot, regularBubsyMark.rotation, m_regBubsyWalksToStoneTime);
			yield return new WaitForSeconds(Time.deltaTime * 0.65f);
		}
		yield return new WaitForSeconds(1f);
		float timer = 0f;
		int count = 0;
		AudioSource.PlayClipAtPoint(rockBuildSound, regularBubsy.position);
		while (count < stones.Length)
		{
			StartCoroutine(ScaleStone(stones[count].transform, 2f + 0.1f * (float)(stones.Length - count)));
			count++;
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(2.1f);
		cheer.Play();
		main.transform.position = cam02.transform.position;
		main.transform.rotation = cam02.transform.rotation;
		main.transform.EasePositionTo(cam02.transform.position + cam02.transform.forward * -5f, 20f, AxKEasing.EaseType.Linear);
		yield return new WaitForSeconds(12f);
		bosa.Play();
		yield return new WaitForSeconds(8.4f);
		bosa.Stop();
		main.transform.position = cam02.transform.position;
		main.transform.rotation = cam02.transform.rotation;
		AudioSource.PlayClipAtPoint(bubsIntrupts, main.transform.position);
		Shake(2f, 1f);
		DialogBox.Show("not so fast", 2f, offscreenChat, 0.5f, 1.2f);
		yield return new WaitForSeconds(2.4f);
		adultBubsyFlyIn.gameObject.SetActive(value: true);
		adultBubsyFlyIn.gameObject.SetActive(value: true);
		Vector3 adStartPos = adultBubsyFlyIn.position;
		Quaternion adStartRot = adultBubsyFlyIn.rotation;
		m_regBubsyWalksToStoneTime = 0f;
		while (m_regBubsyWalksToStoneTime < 1f)
		{
			m_regBubsyWalksToStoneTime += Time.deltaTime * 0.65f;
			adultBubsyFlyIn.position = Vector3.Lerp(adStartPos, adultBubsyFlyInMark.position, m_regBubsyWalksToStoneTime);
			adultBubsyFlyIn.rotation = Quaternion.Lerp(adStartRot, adultBubsyFlyInMark.rotation, m_regBubsyWalksToStoneTime);
			if (m_regBubsyWalksToStoneTime > 0.8f && m_regBubsyWalksToStoneTime - Time.deltaTime * 0.65f <= 0.8f)
			{
				AudioSource.PlayClipAtPoint(breakSound, adultBubsyFlyIn.position);
				for (int i = 0; i < stonesR.Length; i++)
				{
					stonesR[i].isKinematic = false;
				}
			}
			yield return new WaitForSeconds(Time.deltaTime * 0.65f);
		}
		yield return new WaitForSeconds(0.1f);
		adultBubsyFlyIn.gameObject.SetActive(value: false);
		adultBubsyFlyInMark.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(0.4f);
		adultBubsyFlyInMark.Rotate(0f, 180f, 0f);
		yield return new WaitForSeconds(1.4f);
		sting.Play();
		main.transform.EasePositionTo(cam03.position, 1.5f, AxKEasing.EaseType.EaseOutCubic);
		main.transform.EaseLocalRotationTo(cam03.localRotation, 1.5f, AxKEasing.EaseType.EaseOutCubic);
		Coroutine tempCo = StartCoroutine(TextSpam());
		yield return new WaitForSeconds(14f);
		killShake = true;
		glass.Play();
		shatteredGlass.gameObject.SetActive(value: true);
		DialogController.instance.HideAllDialog();
		for (int j = 0; j < shatteredGlass.childCount; j++)
		{
			shatteredGlass.GetChild(j).GetComponent<Rigidbody>().AddForce(shatterPoint.position - shatteredGlass.transform.position, ForceMode.Impulse);
			shatteredGlass.GetChild(j).GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.insideUnitCircle * 20f, ForceMode.Impulse);
		}
		normalGlass.gameObject.SetActive(value: false);
		mirrorBubsies.gameObject.SetActive(value: false);
		StopCoroutine(tempCo);
		yield return new WaitForSeconds(3f);
		boysAreBack.Play();
		FightCountingDown = true;
		main.transform.position = cam04.transform.position;
		main.transform.rotation = cam04.transform.rotation;
		shatteredGlass.gameObject.SetActive(value: false);
		DialogBox.Show("what will you do with a second chance bubsy?", 4f, adultBubsyFlyInMark, 0.9f, 1.3f);
		yield return new WaitForSeconds(5f);
		for (int k = 0; k < stonesR.Length; k++)
		{
			stonesR[k].GetComponent<Collider>().enabled = false;
		}
		m_sendGibsToReform = true;
		float shitTimer = 0f;
		while (shitTimer < 3f)
		{
			int valid = 0;
			Vector3 centerPos = Vector3.zero;
			for (int l = 0; l < stonesR.Length; l++)
			{
				if (stonesR[l].transform.position.y > -20f)
				{
					centerPos += stonesR[l].transform.position;
					valid++;
				}
			}
			centerPos /= (float)valid;
			shitTimer += Time.deltaTime;
			main.transform.position = cam06.transform.position;
			main.transform.rotation = Quaternion.LookRotation(centerPos - main.transform.position);
			yield return new WaitForSeconds(Time.deltaTime);
		}
		for (int m = 0; m < stonesR.Length; m++)
		{
			stonesR[m].transform.parent = finalBubsyFakePos;
			stonesR[m].isKinematic = true;
		}
		m_sendGibsToReform = false;
		main.transform.position = cam07.transform.position;
		main.transform.rotation = cam07.transform.rotation;
		AudioSource.PlayClipAtPoint(shine, main.transform.position);
		col.SetActive(value: true);
		fadeToWhite.enabled = true;
		float shitTimer2 = 0f;
		while (shitTimer2 < 5.3f)
		{
			for (int n = 0; n < stonesR.Length; n++)
			{
				stonesR[n].transform.localPosition = Vector3.Lerp(stonesR[n].transform.localPosition, Vector3.up, 0.06f);
				stonesR[n].transform.localScale += Vector3.one * 0.1f;
			}
			finalBubsyFakePos.transform.Rotate(0f, shitTimer2 * 20f, 0f);
			shitTimer2 += 0.03f;
			if (shitTimer2 > 4.5f)
			{
				float num = shitTimer2 - 3.5f;
				num *= 2f;
				fadeToWhite.material.color = new Color(0f, 0f, 0f, AxKEasing.EaseInOutCubic(0f, 1f, num));
			}
			yield return new WaitForSeconds(0.03f);
		}
		yield return new WaitForSeconds(2.03f);
		shitTimer2 = 0f;
		for (int num2 = 0; num2 < stonesR.Length; num2++)
		{
			stonesR[num2].gameObject.SetActive(value: false);
		}
		finalBubsy.gameObject.SetActive(value: true);
		adultBubsyFlyInMark.position = flyMarkPosBehindBubsy.position;
		adultBubsyFlyInMark.rotation = flyMarkPosBehindBubsy.rotation;
		while (shitTimer2 < 0.5f)
		{
			shitTimer2 += 0.03f;
			fadeToWhite.material.color = new Color(0f, 0f, 0f, AxKEasing.EaseOutCubic(0f, 1f, 1f - shitTimer2 * 2f));
			yield return new WaitForSeconds(0.03f);
		}
		killShake = false;
		yield return new WaitForSeconds(2f);
		uzi.SetActive(value: true);
		rpg.SetActive(value: true);
		zuzi2.gameObject.SetActive(value: true);
		zkatana2.gameObject.SetActive(value: true);
		katanana.SetActive(value: true);
		AudioSource.PlayClipAtPoint(gunCok, main.transform.position);
		while (timeTillFight > 0f)
		{
			yield return new WaitForSeconds(0.03f);
		}
		uzi.GetComponent<UziGun>().overrideFire = true;
		katanana.GetComponent<KatanaGun>().overrideFire = true;
		zuzi2.overrideFire = true;
		zkatana2.overrideFire = true;
		adultBubsyFlyInMark.parent = finalBubsy.transform;
		adultBubsyFlyInMark.localPosition = Vector3.forward * -0.4f;
		adultBubsyFlyInMark.localRotation = Quaternion.Euler(0f, -180f, 0f);
		darkbubsy.SetActive(value: true);
		makeBubsyControl.SetActive(value: true);
		float panOutTime = 10f;
		Vector3 camStart = main.transform.position;
		Quaternion camRotStart = main.transform.rotation;
		bool jj = false;
		float timeLeft = boysAreBack.clip.length - songTimer;
		float startTime = songTimer;
		while (songTimer < boysAreBack.clip.length)
		{
			float kk = Mathf.Clamp01((songTimer - startTime) / timeLeft);
			main.transform.position = Vector3.Lerp(camStart, cam05.position, kk * 0.7f);
			main.transform.rotation = Quaternion.Slerp(main.transform.rotation, Quaternion.LookRotation(finalBubsy.transform.position - main.transform.position), Time.deltaTime * 3f);
			panOutTime += Time.deltaTime;
			if (Mathf.Pow(kk, 10f) > 0.3f)
			{
				rpg.GetComponent<RPGGun>().overrideFire = true;
			}
			fadeToBlack.material.color = new Color(0f, 0f, 0f, Mathf.Pow(kk, 10f));
			yield return new WaitForSeconds(Time.deltaTime);
		}
		SceneManager.LoadScene("TextCard_Ending");
	}

	private IEnumerator TextSpam()
	{
		string[] phrases = new string[3] { "no no no", "what have you done!?", "arrrrrrg" };
		float c = 0f;
		float t = 0f;
		float tt = 0f;
		while (tt < 14f)
		{
			tt += 0.02f;
			t += 0.02f;
			Shake(tt * 0.8f, tt * 0.005f);
			if ((double)t > 0.5)
			{
				c += 1f;
				t = 0f;
				int num = UnityEngine.Random.Range(0, phrases.Length);
				GameObject gameObject = new GameObject();
				gameObject.transform.position = mirrorBubsyTalkPoints[(int)Mathf.Repeat(c, mirrorBubsyTalkPoints.Length)].position + UnityEngine.Random.insideUnitSphere * 2f;
				DialogBox.Show(phrases[num], 5.4f, gameObject.transform, 2.3f);
			}
			yield return new WaitForSeconds(0.02f);
		}
	}

	private IEnumerator ScaleStone(Transform transformm, float delay)
	{
		transformm.gameObject.SetActive(value: true);
		Vector3 targetScale = transformm.localScale;
		float increment = 0.01f;
		float timer = 0f;
		while (timer < 1f)
		{
			transformm.localScale = Vector3.LerpUnclamped(Vector3.one * 0.01f, targetScale, AxKEasing.EaseOutBack(0f, 1f, timer));
			timer += increment * 4f;
			yield return new WaitForSeconds(increment);
		}
		yield return new WaitForSeconds(delay);
		stoneBubsy.gameObject.SetActive(value: true);
		regularBubsy.gameObject.SetActive(value: false);
		timer = 0f;
		while (timer < 1f)
		{
			timer += increment * 10f;
			transformm.localScale = Vector3.Lerp(targetScale, Vector3.zero, timer);
			yield return new WaitForSeconds(increment);
		}
	}

	public void Shake(float frequency, float amplitude)
	{
		m_cameraShakeFrequency += frequency;
		m_cameraShakeAmplitude += amplitude;
	}

	private void UpdateCameraShake()
	{
		m_cameraShakeTime += Time.deltaTime * (m_cameraShakeFrequency * 2f + 1f);
		if (m_cameraShakeTime > 1000f && m_cameraShakeFrequency <= 0f)
		{
			m_cameraShakeTime = 0f;
		}
		float cameraShakeTime = m_cameraShakeTime;
		float num = 30f * m_cameraShakeAmplitude;
		m_cameraShakeRotation = Quaternion.Euler(P(cameraShakeTime + 2.1f, cameraShakeTime + 0.1f) * num, P(cameraShakeTime + 12.1f, cameraShakeTime + 1.1f) * num, P(cameraShakeTime + 0.1f, cameraShakeTime + 0.9f) * num);
		cameraShakeTime += 1.4f;
		m_cameraShakePosition = new Vector3(P(cameraShakeTime + 2.1f, cameraShakeTime + 0.1f), P(cameraShakeTime + 12.1f, cameraShakeTime + 1.1f), P(cameraShakeTime + 0.1f, cameraShakeTime + 0.9f)) * m_cameraShakeAmplitude;
		m_cameraShakeFrequency = Mathf.Clamp(m_cameraShakeFrequency - Time.deltaTime * ((!killShake) ? 2f : 20f), 0f, m_cameraShakeFrequency);
		m_cameraShakeAmplitude = Mathf.Clamp(m_cameraShakeAmplitude - Time.deltaTime * ((!killShake) ? 1f : 20f), 0f, m_cameraShakeAmplitude);
	}

	private float P(float x, float y)
	{
		return Mathf.PerlinNoise(x, y) - 0.5f;
	}
}
