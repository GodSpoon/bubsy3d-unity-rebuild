using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class GraveIntroController : MonoBehaviour
{
	public float Length = 4f;

	public string NextSceneName = "graveyard";

	public Vector3 StartVelocity;

	public Vector3 StartAngularVelocity;

	public Rigidbody Bubs;

	private void Awake()
	{
		StartCoroutine(Co_Sequence());
	}

	private IEnumerator Co_Sequence()
	{
		Bubs.velocity = StartVelocity;
		Bubs.angularVelocity = StartAngularVelocity;
		yield return new WaitForSeconds(Length);
		SceneManager.LoadScene(NextSceneName);
	}
}
