using UnityEngine;
using System.Collections;
	public class CrateEffect : MonoBehaviour
	{
		public bool _testPlay;

		public ParticleSystem ParticleSystem;

		public Animation Animation;

		public float WeaponDelay;

		public Transform WeaponRoot;

		public float WeaponLerpSpeed = 10f;

		public float WeaponLerpAccelerate = 0.5f;

		public float WeaponRotateSpeed = 45f;

		public Transform[] WeaponRootsOnBubsy;

		public AudioClip WeaponGetSound;

		public AudioClip OpenSound;

		private void Update()
		{
			if (_testPlay)
			{
				_testPlay = false;
				PlayEffect();
			}
		}

		public void PlayEffect()
		{
			AudioSource.PlayClipAtPoint(OpenSound, base.transform.position);
			ParticleSystem.Play();
			Animation.Play();
			StartCoroutine(Co_WeaponEffect());
		}

		private IEnumerator Co_WeaponEffect()
		{
			Transform bubs = VarShare.playerTrans;
			yield return new WaitForSeconds(WeaponDelay);
			WeaponRoot.gameObject.SetActive(value: true);
			float speed = WeaponLerpSpeed;
			while ((double)Vector3.Distance(WeaponRoot.position, bubs.position) > 0.15)
			{
				WeaponRoot.position = Vector3.MoveTowards(WeaponRoot.position, bubs.position, Time.deltaTime * speed);
				speed += Time.deltaTime * WeaponLerpAccelerate;
				WeaponRoot.Rotate(Vector3.up, Time.deltaTime * WeaponRotateSpeed);
				yield return null;
			}
			WeaponRoot.gameObject.SetActive(value: false);
			Transform[] weaponRootsOnBubsy = WeaponRootsOnBubsy;
			foreach (Transform transform in weaponRootsOnBubsy)
			{
				transform.gameObject.SetActive(value: true);
			}
			AudioSource.PlayClipAtPoint(WeaponGetSound, WeaponRoot.position);
		}
	}
