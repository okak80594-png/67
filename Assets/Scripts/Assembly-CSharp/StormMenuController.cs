using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StormMenuController : MonoBehaviour
{
	[Header("Existing Menu UI")]
	public RawImage stormBackground;

	public RawImage vignetteOverlay;

	[Tooltip("Assign the UI Image displaying Baldi in the title.")]
	public Graphic baldiTitleImage;

	[Header("Materials")]
	public Material stormMaterial;

	public Material vignetteMaterial;

	[Header("Thunder Audio")]
	public AudioSource thunderAudioSource;

	public AudioClip[] thunderClips;

	[Range(0f, 1f)]
	public float thunderVolume = 0.85f;

	[Tooltip("Thunder sounds slightly after the lightning is seen.")]
	public float thunderDelay = 0.25f;

	[Header("Strike Timing")]
	public float minimumTimeBetweenStrikes = 3f;

	public float maximumTimeBetweenStrikes = 8f;

	public float flashFadeSeconds = 0.3f;

	[Tooltip("Chance of a second quick flash after the first.")]
	[Range(0f, 1f)]
	public float doubleFlashChance = 0.45f;

	[Header("Baldi Lighting")]
	public Color lightningTitleColor = new Color(0.65f, 0.95f, 1f, 1f);

	[Tooltip("Dim the image between strikes for a stronger contrast.")]
	[Range(0f, 1f)]
	public float idleTitleBrightness = 0.6f;

	private Material runtimeStormMaterial;

	private Material runtimeVignetteMaterial;

	private Color originalTitleColor;

	private float currentFlash;

	private void Start()
	{
		if (stormBackground == null || stormMaterial == null)
		{
			Debug.LogError("StormMenuController: Assign Storm Background and Storm Material.", this);
			base.enabled = false;
			return;
		}
		runtimeStormMaterial = new Material(stormMaterial);
		stormBackground.material = runtimeStormMaterial;
		stormBackground.raycastTarget = false;
		if (vignetteOverlay != null && vignetteMaterial != null)
		{
			runtimeVignetteMaterial = new Material(vignetteMaterial);
			vignetteOverlay.material = runtimeVignetteMaterial;
			vignetteOverlay.raycastTarget = false;
		}
		if (baldiTitleImage != null)
		{
			originalTitleColor = baldiTitleImage.color;
			UpdateTitleLighting(0f);
		}
		if (thunderAudioSource != null)
		{
			thunderAudioSource.playOnAwake = false;
			thunderAudioSource.spatialBlend = 0f;
		}
		StartCoroutine(StormLoop());
	}

	private void Update()
	{
		float unscaledTime = Time.unscaledTime;
		if (runtimeStormMaterial != null)
		{
			runtimeStormMaterial.SetFloat("_AnimTime", unscaledTime);
		}
		if (runtimeVignetteMaterial != null)
		{
			runtimeVignetteMaterial.SetFloat("_AnimTime", unscaledTime);
		}
	}

	private IEnumerator StormLoop()
	{
		while (true)
		{
			float num = Mathf.Max(0.1f, minimumTimeBetweenStrikes);
			float maxInclusive = Mathf.Max(num, maximumTimeBetweenStrikes);
			yield return new WaitForSecondsRealtime(Random.Range(num, maxInclusive));
			float value = Random.Range(0.18f, 0.82f);
			float seed = Random.Range(1f, 1000f);
			runtimeStormMaterial.SetFloat("_StrikeX", value);
			runtimeStormMaterial.SetFloat("_Seed", seed);
			StartCoroutine(PlayDelayedThunder());
			yield return StartCoroutine(FlashOnce(1f));
			if (Random.value < doubleFlashChance)
			{
				yield return new WaitForSecondsRealtime(0.09f);
				runtimeStormMaterial.SetFloat("_Seed", seed + 10f);
				yield return StartCoroutine(FlashOnce(0.65f));
			}
		}
	}

	private IEnumerator FlashOnce(float peak)
	{
		SetFlash(peak);
		float duration = Mathf.Max(0.01f, flashFadeSeconds);
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.unscaledDeltaTime;
			SetFlash(Mathf.Lerp(peak, 0f, Mathf.Clamp01(elapsed / duration)));
			yield return null;
		}
		SetFlash(0f);
	}

	private void SetFlash(float amount)
	{
		currentFlash = Mathf.Clamp01(amount);
		if (runtimeStormMaterial != null)
		{
			runtimeStormMaterial.SetFloat("_Flash", currentFlash);
		}
		UpdateTitleLighting(currentFlash);
	}

	private void UpdateTitleLighting(float flash)
	{
		if (!(baldiTitleImage == null))
		{
			Color a = originalTitleColor * idleTitleBrightness;
			a.a = originalTitleColor.a;
			Color b = lightningTitleColor;
			b.a = originalTitleColor.a;
			baldiTitleImage.color = Color.Lerp(a, b, flash);
		}
	}

	private IEnumerator PlayDelayedThunder()
	{
		yield return new WaitForSecondsRealtime(Mathf.Max(0f, thunderDelay));
		if (!(thunderAudioSource == null) && thunderClips != null && thunderClips.Length != 0)
		{
			AudioClip audioClip = thunderClips[Random.Range(0, thunderClips.Length)];
			if (audioClip != null)
			{
				thunderAudioSource.PlayOneShot(audioClip, thunderVolume);
			}
		}
	}

	private void OnDestroy()
	{
		if (runtimeStormMaterial != null)
		{
			Object.Destroy(runtimeStormMaterial);
		}
		if (runtimeVignetteMaterial != null)
		{
			Object.Destroy(runtimeVignetteMaterial);
		}
	}
}
