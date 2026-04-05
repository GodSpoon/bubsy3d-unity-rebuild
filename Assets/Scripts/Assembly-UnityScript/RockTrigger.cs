using System.Collections;
using UnityEngine;

public class RockTrigger : MonoBehaviour
{
	public Transform posObj;
	public Transform posObj2;
	public string loadSceneName = "graveyard_intro";
	public MonoBehaviour cam1;
	public MonoBehaviour cam2;

	public RockTrigger()
	{
		loadSceneName = "graveyard_intro";
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("bubsy"))
		{
			StartCoroutine(Trigger());
		}
		else if (other.name.StartsWith("ghost"))
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene("hell");
		}
	}

	public IEnumerator Trigger()
	{
		cam1.enabled = false;
		Camera.main.ResetWorldToCameraMatrix();
		ThirdPersonController bubs = GameObject.Find("bubsy").GetComponent<ThirdPersonController>();
		bubs.enabled = false;
		Camera cam = Camera.main;

		// Move to posObj
		while (Vector3.Distance(bubs.transform.position, posObj.position) > 0.05f)
		{
			bubs.transform.position = Vector3.MoveTowards(bubs.transform.position, posObj.position, Time.deltaTime * 1.5f);
			cam.transform.position = Vector3.MoveTowards(cam.transform.position, bubs.transform.position + Vector3.up * 1.5f + posObj.transform.forward * -5f, Time.deltaTime * 6f);
			cam.transform.rotation = Quaternion.RotateTowards(cam.transform.rotation, posObj.rotation, Time.deltaTime * 30f);
			yield return null;
		}
		bubs.transform.position = posObj.position;
		((ThirdPersonPlayerAnimation)bubs.transform.GetChild(0).GetComponent<ThirdPersonPlayerAnimation>()).enabled = false;
		bubs.transform.GetChild(0).GetComponent<Animation>().Stop();

		yield return new WaitForSeconds(0.25f);

		// Rotate
		while (Quaternion.Angle(bubs.transform.rotation, posObj.rotation) > 0.05f)
		{
			bubs.transform.rotation = Quaternion.RotateTowards(bubs.transform.rotation, posObj.rotation, Time.deltaTime * 45f);
			cam.transform.position = Vector3.MoveTowards(cam.transform.position, bubs.transform.position + Vector3.up * 1.5f + posObj.transform.forward * -5f, Time.deltaTime * 6f);
			cam.transform.rotation = Quaternion.RotateTowards(cam.transform.rotation, posObj.rotation, Time.deltaTime * 30f);
			yield return null;
		}
		bubs.transform.rotation = posObj.rotation;
		cam2.enabled = false;

		yield return new WaitForSeconds(0.25f);

		((ThirdPersonPlayerAnimation)bubs.transform.GetChild(0).GetComponent<ThirdPersonPlayerAnimation>()).enabled = true;
		bubs.transform.GetChild(0).GetComponent<Animation>().Play();

		// Move to posObj2
		while (Vector3.Distance(bubs.transform.position, posObj2.position) > 0.05f)
		{
			bubs.transform.position = Vector3.MoveTowards(bubs.transform.position, posObj2.position, Time.deltaTime * 1f);
			cam.fieldOfView = Mathf.MoveTowards(cam.fieldOfView, 2f, Time.deltaTime * 8f);
			yield return null;
		}

		yield return new WaitForSeconds(0.25f);

		UnityEngine.SceneManagement.SceneManager.LoadScene(loadSceneName);
	}
}
