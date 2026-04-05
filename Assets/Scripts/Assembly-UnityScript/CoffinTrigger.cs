using System.Collections;
using UnityEngine;

public class CoffinTrigger : MonoBehaviour
{
	public Transform posObj;
	public string loadSceneName = "coffinride";
	public Transform doorTrans;
	public Transform doorClosed;
	public Transform coffin;
	public Transform coffinFall;
	public MonoBehaviour cam1;
	public MonoBehaviour cam2;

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
		cam2.enabled = true;
		Camera.main.ResetWorldToCameraMatrix();
		ThirdPersonController bubs = GameObject.Find("bubsy").GetComponent<ThirdPersonController>();
		bubs.enabled = false;

		// Move to position
		while (Vector3.Distance(bubs.transform.position, posObj.position) > 0.05f)
		{
			bubs.transform.position = Vector3.MoveTowards(bubs.transform.position, posObj.position, Time.deltaTime * 5f);
			yield return null;
		}
		bubs.transform.position = posObj.position;
		((ThirdPersonPlayerAnimation)bubs.transform.GetChild(0).GetComponent<ThirdPersonPlayerAnimation>()).enabled = false;
		bubs.transform.GetChild(0).GetComponent<Animation>().Stop();
		SpringFollowCamera cam = Camera.main.GetComponent<SpringFollowCamera>();

		yield return new WaitForSeconds(1f);

		// Door rotation
		Quaternion wantedRotation = Quaternion.identity;
		while (Quaternion.Angle(doorTrans.localRotation, wantedRotation) > 0.05f)
		{
			doorTrans.localRotation = Quaternion.RotateTowards(doorTrans.localRotation, wantedRotation, Time.deltaTime * 20f);
			yield return null;
		}
		bubs.transform.GetChild(0).gameObject.SetActive(false);
		bubs.GetComponent<Collider>().isTrigger = true;
		doorTrans.localRotation = wantedRotation;

		yield return new WaitForSeconds(0.5f);

		// Coffin rotation
		while (Quaternion.Angle(coffin.rotation, coffinFall.rotation) > 0.05f)
		{
			coffin.rotation = Quaternion.RotateTowards(coffin.rotation, coffinFall.rotation, Time.deltaTime * 20f);
			yield return null;
		}
		coffin.rotation = coffinFall.rotation;

		yield return new WaitForSeconds(1f);

		coffin.GetComponent<Collider>().isTrigger = false;
		coffin.gameObject.AddComponent<Rigidbody>();

		yield return new WaitForSeconds(5f);

		UnityEngine.SceneManagement.SceneManager.LoadScene(loadSceneName);
	}
}
