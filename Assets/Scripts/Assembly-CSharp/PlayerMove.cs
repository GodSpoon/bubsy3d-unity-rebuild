using UnityEngine;
public class PlayerMove : MonoBehaviour
{
	private CharacterController charcont;

	public float rotationSpeed;

	public float movementSpeed;

	private void Start()
	{
		charcont = GetComponent<CharacterController>();
	}

	private void Update()
	{
		charcont.Move(Input.GetAxis("Vertical") * charcont.transform.forward * movementSpeed * Time.deltaTime);
		charcont.transform.Rotate(Input.GetAxis("Horizontal") * Vector3.up * rotationSpeed * Time.deltaTime);
	}
}
