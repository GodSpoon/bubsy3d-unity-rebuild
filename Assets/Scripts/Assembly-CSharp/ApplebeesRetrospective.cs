using UnityEngine;
using System.Collections;
using System;

public class ApplebeesRetrospective : MonoBehaviour
{
	public enum CutsceneActor
	{
		Bubsy,
		AdultBubsy,
		Narrator
	}

	private bool isPlaying;

	[Header("Player stuff")]
	public GameObject player;

	public GameObject playerCamera;

	[Header("Cutscene stuff")]
	public GameObject cutsceneCamera;

	public float dialogScale = 1f;

	public Transform bubsyDialogBoxTransform;

	public Transform adultBubsyDialogTransform;

	public Transform narratorDialogTransform;

	public Light cutsceneSpotlight;

	private float cutsceneSpotlightStartIntensity;

	public GameObject cutsceneHolder;

	public AudioClip bgm;

	public AudioClip afterSound;

	[Header("Dialog")]
	public CutsceneShot[] shotlist;

	public GameObject exitDoor;

	public GameObject setOnAfterCutscene;

	private Vector3 mainCameraOriginalPosition;

	private Color ambientLight;

	private void Start()
	{
		ambientLight = RenderSettings.ambientLight;
		cutsceneSpotlightStartIntensity = cutsceneSpotlight.intensity;
		cutsceneHolder.SetActive(value: false);
		cutsceneCamera.SetActive(value: false);
		setOnAfterCutscene.SetActive(value: false);
		exitDoor.SetActive(value: true);
	}

	private void Update()
	{
		if (Application.isEditor && Input.GetKeyDown(KeyCode.K))
		{
			PlayCutscene();
		}
		if (isPlaying)
		{
			playerCamera.transform.position = cutsceneCamera.transform.position;
		}
	}

	public void PlayCutscene()
	{
		if (!isPlaying)
		{
			StartCoroutine(CutsceneRoutine());
		}
	}

	private IEnumerator CutsceneRoutine()
	{
		isPlaying = true;
		SetPlayerActive(setActive: false);
		mainCameraOriginalPosition = playerCamera.transform.position;
		SetSceneLighting(setLights: false);
		GameObject bgmObj = new GameObject("BGM");
		AudioSource bgmAudio = bgmObj.AddComponent<AudioSource>();
		bgmAudio.clip = bgm;
		bgmObj.transform.position = cutsceneCamera.transform.position;
		bgmAudio.loop = true;
		bgmAudio.Play();
		AudioSource ambience = GameObject.Find("Ambience").GetComponent<AudioSource>();
		ambience.volume = 0f;
		cutsceneCamera.SetActive(value: true);
		cutsceneSpotlight.intensity = 0f;
		cutsceneHolder.SetActive(value: true);
		yield return new WaitForSeconds(2f);
		float spotlightFadeSpeed = 0.4f;
		float intensityT = 0f;
		while (intensityT < 1f)
		{
			cutsceneSpotlight.intensity = Mathf.Lerp(0f, cutsceneSpotlightStartIntensity, intensityT);
			intensityT += spotlightFadeSpeed * Time.deltaTime;
			yield return 0;
		}
		yield return new WaitForSeconds(2f);
		for (int i = 0; i < shotlist.Length; i++)
		{
			PlayCutsceneDialog(shotlist[i]);
			yield return new WaitForSeconds(shotlist[i].time.x + shotlist[i].time.y);
		}
		cutsceneHolder.SetActive(value: false);
		SetSceneLighting(setLights: true);
		cutsceneCamera.SetActive(value: false);
		playerCamera.transform.position = mainCameraOriginalPosition;
		SetPlayerActive(setActive: true);
		isPlaying = false;
		setOnAfterCutscene.SetActive(value: true);
		exitDoor.SetActive(value: false);
		AudioSource.PlayClipAtPoint(afterSound, cutsceneCamera.transform.position);
		UnityEngine.Object.Destroy(bgmAudio.gameObject);
		ambience.volume = 1f;
	}

	private void PlayCutsceneDialog(CutsceneShot shot)
	{
		Transform target = null;
		switch (shot.actor)
		{
		case CutsceneActor.Bubsy:
			target = bubsyDialogBoxTransform;
			break;
		case CutsceneActor.AdultBubsy:
			target = adultBubsyDialogTransform;
			break;
		case CutsceneActor.Narrator:
			target = narratorDialogTransform;
			break;
		}
		DialogBox.Show(shot.text, shot.time.x, target, dialogScale);
	}

	private void SetPlayerActive(bool setActive)
	{
		player.SetActive(setActive);
		playerCamera.SetActive(setActive);
	}

	private void SetSceneLighting(bool setLights)
	{
		Light[] array = UnityEngine.Object.FindObjectsOfType<Light>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i].gameObject == cutsceneSpotlight.gameObject))
			{
				array[i].enabled = setLights;
			}
		}
		if (setLights)
		{
			RenderSettings.ambientLight = ambientLight;
		}
		else
		{
			RenderSettings.ambientLight = Color.black;
		}
	}
}
