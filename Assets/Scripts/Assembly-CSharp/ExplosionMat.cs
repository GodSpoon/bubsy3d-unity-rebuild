using UnityEngine;
using System.Collections.Generic;
public class ExplosionMat : MonoBehaviour
{
	private string[] qualitySel = new string[3] { "QUALITY_LOW", "QUALITY_MED", "QUALITY_HIGH" };

	private bool doUpdate = true;

	private float _radius;

	public Texture2D _ramp;

	public Texture2D _noise;

	public Material ExplosionMaterial;

	public float _heat = 1f;

	private float useheat = 1f;

	public float _alpha = 1f;

	private float usealpha = 1f;

	public float _scrollSpeed = 1f;

	private float usescroll = 1f;

	public float _frequency = 1f;

	private float usefreq = 1f;

	public bool _scattering = true;

	private bool usescatter = true;

	public int _octaves = 4;

	private int useoctaves = 4;

	public int _quality = 2;

	private int usequality = 2;

	private void Start()
	{
		GetComponent<Renderer>().material = new Material(ExplosionMaterial);
		UpdateShaderProperties();
	}

	private void Update()
	{
		if (doUpdate)
		{
			Material sharedMaterial = GetComponent<Renderer>().sharedMaterial;
			float num = Mathf.Min(base.transform.lossyScale.x, Mathf.Min(base.transform.lossyScale.y, base.transform.lossyScale.z));
			if (num != _radius)
			{
				_radius = num;
				sharedMaterial.SetFloat("_Radius", _radius / 2.03f - 2f);
			}
			if (useheat != _heat)
			{
				useheat = _heat;
				sharedMaterial.SetFloat("_Heat", _heat);
			}
			if (usealpha != _alpha)
			{
				usealpha = _alpha;
				sharedMaterial.SetFloat("_Alpha", _alpha);
			}
			if (usescroll != _scrollSpeed)
			{
				usescroll = _scrollSpeed;
				sharedMaterial.SetFloat("_ScrollSpeed", _scrollSpeed);
			}
			if (usefreq != _frequency)
			{
				usefreq = _frequency;
				sharedMaterial.SetFloat("_Frequency", _frequency);
			}
			if (usescatter != _scattering || useoctaves != _octaves || usequality != _quality)
			{
				usescatter = _scattering;
				useoctaves = _octaves;
				usequality = _quality;
				SetShaderKeywords();
			}
		}
	}

	public void UpdateShaderProperties()
	{
		Material sharedMaterial = GetComponent<Renderer>().sharedMaterial;
		sharedMaterial.SetTexture("_RampTex", _ramp);
		sharedMaterial.SetTexture("_MainTex", _noise);
		sharedMaterial.SetFloat("_Heat", _heat);
		sharedMaterial.SetFloat("_Alpha", _alpha);
		sharedMaterial.SetFloat("_ScrollSpeed", _scrollSpeed);
		sharedMaterial.SetFloat("_Frequency", _frequency);
		SetShaderKeywords();
	}

	private void SetShaderKeywords()
	{
		List<string> list = new List<string>();
		list.Add((!_scattering) ? "SCATTERING_OFF" : "SCATTERING_ON");
		list.Add("OCTAVES_" + _octaves);
		list.Add(qualitySel[_quality]);
		List<string> list2 = list;
		GetComponent<Renderer>().sharedMaterial.shaderKeywords = list2.ToArray();
	}
}
