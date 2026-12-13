using UnityEngine;
using UnityEngine.UI;

public class BaldiVignette : MonoBehaviour
{
	[Header("References")]
	public Transform player;

	public Transform baldi;

	public Camera mainCamera;

	public Image vignetteImage;

	public Image screenBlurOverlay;

	[Header("Distance Settings")]
	public float startDistance = 65f;

	public float maxDangerDistance = 12f;

	public float smoothSpeed = 6f;

	[Header("Audio Deafening (Low-Pass Muffler)")]
	public float normalCutoffFreq = 22000f;

	public float deafCutoffFreq = 450f;

	[Header("Camera Tension & Blur")]
	public float normalFOV = 60f;

	public float dangerFOV = 74f;

	public float maxBlurAlpha = 0.45f;

	private AudioLowPassFilter lowPassFilter;

	private float currentIntensity;

	private void Start()
	{
		if (mainCamera != null)
		{
			normalFOV = mainCamera.fieldOfView;
			lowPassFilter = mainCamera.GetComponent<AudioLowPassFilter>();
			if (lowPassFilter == null)
			{
				lowPassFilter = mainCamera.gameObject.AddComponent<AudioLowPassFilter>();
			}
			lowPassFilter.cutoffFrequency = normalCutoffFreq;
		}
		SetImageAlpha(vignetteImage, 0f);
		SetImageAlpha(screenBlurOverlay, 0f);
	}

	private void Update()
	{
		if (!(player == null) && !(baldi == null))
		{
			float target = 0f;
			if (baldi.gameObject.activeInHierarchy)
			{
				float value = Vector3.Distance(player.position, baldi.position);
				target = Mathf.InverseLerp(startDistance, maxDangerDistance, value);
			}
			currentIntensity = Mathf.MoveTowards(currentIntensity, target, smoothSpeed * Time.deltaTime);
			SetImageAlpha(vignetteImage, currentIntensity);
			if (lowPassFilter != null)
			{
				float t = currentIntensity * currentIntensity;
				lowPassFilter.cutoffFrequency = Mathf.Lerp(normalCutoffFreq, deafCutoffFreq, t);
			}
			if (mainCamera != null)
			{
				mainCamera.fieldOfView = Mathf.Lerp(normalFOV, dangerFOV, currentIntensity);
			}
			SetImageAlpha(screenBlurOverlay, currentIntensity * maxBlurAlpha);
		}
	}

	private void SetImageAlpha(Image img, float a)
	{
		if (!(img == null))
		{
			Color color = img.color;
			color.a = a;
			img.color = color;
		}
	}
}
