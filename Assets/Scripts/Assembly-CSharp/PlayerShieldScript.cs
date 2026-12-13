using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PlayerShieldScript : MonoBehaviour
{
	[Header("References")]
	public Image shieldOverlay;

	public TMP_Text cooldownText;

	public TMP_Text usesText;

	public Transform cameraTransform;

	public AudioSource audioSource;

	[Header("Audio Clips")]
	public AudioClip shieldActivateSound;

	public AudioClip shieldImpactSound;

	[Header("Shield Timings & Limits")]
	public int maxShieldUses = 15;

	public float activeDuration = 4f;

	public float flickerDuration = 2f;

	public float cooldownDuration = 30f;

	public float fadeInSpeed = 6f;

	public float uiFadeOutSpeed = 1.5f;

	[Header("Impact & Knockback")]
	public float knockbackDistance = 45f;

	public float knockbackSlideSpeed = 75f;

	public float shakeDuration = 0.65f;

	public float shakeIntensity = 0.85f;

	[HideInInspector]
	public bool isShieldActive;

	private int usesRemaining;

	private bool isOnCooldown;

	private float cooldownTimer;

	private Material runtimeMat;

	private bool permanentlyDisabled;

	private void Start()
	{
		usesRemaining = maxShieldUses;
		if (shieldOverlay != null)
		{
			runtimeMat = Object.Instantiate(shieldOverlay.material);
			shieldOverlay.material = runtimeMat;
			SetOverlayAlpha(0f);
		}
		UpdateShieldUI();
	}

	private void Update()
	{
		if (permanentlyDisabled)
		{
			return;
		}
		if (isOnCooldown && usesRemaining > 0)
		{
			cooldownTimer -= Time.deltaTime;
			if (cooldownTimer <= 0f)
			{
				cooldownTimer = 0f;
				isOnCooldown = false;
			}
		}
		UpdateShieldUI();
		if ((Input.GetKeyDown(KeyCode.Q) || MobileInput.ShieldDown) && !isShieldActive && !isOnCooldown && usesRemaining > 0 && Time.timeScale > 0f)
		{
			usesRemaining--;
			StartCoroutine(ShieldLifecycleRoutine());
		}
	}

	private void UpdateShieldUI()
	{
		if (usesText != null)
		{
			usesText.text = "SHIELD USES: " + usesRemaining;
			usesText.color = ((usesRemaining <= 0) ? Color.red : Color.white);
		}
		if (cooldownText != null)
		{
			if (isShieldActive)
			{
				cooldownText.text = "SHIELD ACTIVE";
				cooldownText.color = Color.cyan;
			}
			else if (usesRemaining <= 0)
			{
				cooldownText.text = "NO SHIELD LEFT";
				cooldownText.color = Color.red;
			}
			else if (isOnCooldown)
			{
				cooldownText.text = "SHIELD: " + Mathf.CeilToInt(cooldownTimer) + "s";
				cooldownText.color = Color.gray;
			}
			else
			{
				cooldownText.text = "SHIELD [Q]";
				cooldownText.color = Color.white;
			}
		}
	}

	private IEnumerator ShieldLifecycleRoutine()
	{
		isShieldActive = true;
		isOnCooldown = true;
		cooldownTimer = cooldownDuration;
		UpdateShieldUI();
		if (audioSource != null && shieldActivateSound != null)
		{
			audioSource.PlayOneShot(shieldActivateSound);
		}
		float alpha = 0f;
		while (alpha < 1f && isShieldActive)
		{
			alpha = Mathf.MoveTowards(alpha, 1f, fadeInSpeed * Time.deltaTime);
			SetOverlayAlpha(alpha);
			yield return null;
		}
		yield return new WaitForSeconds(activeDuration);
		float flickerTimer = 0f;
		while (flickerTimer < flickerDuration && isShieldActive)
		{
			flickerTimer += Time.deltaTime;
			float overlayAlpha = ((Mathf.Sin(Time.time * 45f) > 0f) ? 0.9f : 0.15f);
			SetOverlayAlpha(overlayAlpha);
			yield return null;
		}
		isShieldActive = false;
		SetOverlayAlpha(0f);
		if (runtimeMat != null)
		{
			runtimeMat.SetFloat("_FlashAmount", 0f);
		}
		if (usesRemaining <= 0)
		{
			permanentlyDisabled = true;
			UpdateShieldUI();
			StartCoroutine(FadeOutTextsRoutine());
		}
	}

	private IEnumerator FadeOutTextsRoutine()
	{
		float alpha = 1f;
		while (alpha > 0f)
		{
			alpha = Mathf.MoveTowards(alpha, 0f, uiFadeOutSpeed * Time.deltaTime);
			if (usesText != null)
			{
				Color color = usesText.color;
				color.a = alpha;
				usesText.color = color;
			}
			if (cooldownText != null)
			{
				Color color2 = cooldownText.color;
				color2.a = alpha;
				cooldownText.color = color2;
			}
			yield return null;
		}
		if (usesText != null)
		{
			usesText.gameObject.SetActive(value: false);
		}
		if (cooldownText != null)
		{
			cooldownText.gameObject.SetActive(value: false);
		}
	}

	public void TriggerShieldBlock(Transform baldiTransform)
	{
		if (audioSource != null && shieldImpactSound != null)
		{
			audioSource.PlayOneShot(shieldImpactSound);
		}
		StartCoroutine(ImpactFlashRoutine());
		StartCoroutine(ViolentScreenShakeRoutine());
		StartCoroutine(SlideBaldiAwayRoutine(baldiTransform));
	}

	private IEnumerator ImpactFlashRoutine()
	{
		if (!(runtimeMat == null))
		{
			runtimeMat.SetFloat("_FlashAmount", 1f);
			SetOverlayAlpha(1f);
			float t = 0f;
			while (t < 0.35f)
			{
				t += Time.deltaTime;
				runtimeMat.SetFloat("_FlashAmount", Mathf.Lerp(1f, 0f, t / 0.35f));
				yield return null;
			}
			runtimeMat.SetFloat("_FlashAmount", 0f);
		}
	}

	private IEnumerator ViolentScreenShakeRoutine()
	{
		if (cameraTransform == null)
		{
			yield break;
		}
		CameraScript camScript = cameraTransform.GetComponent<CameraScript>();
		if (!(camScript == null))
		{
			float elapsed = 0f;
			while (elapsed < shakeDuration)
			{
				elapsed += Time.deltaTime;
				float num = 1f - elapsed / shakeDuration;
				camScript.shakeOffset = Random.insideUnitSphere * shakeIntensity * num;
				camScript.shakeRotation = Random.insideUnitSphere * (shakeIntensity * 12f) * num;
				yield return null;
			}
			camScript.shakeOffset = Vector3.zero;
			camScript.shakeRotation = Vector3.zero;
		}
	}

	private IEnumerator SlideBaldiAwayRoutine(Transform baldiTransform)
	{
		if (baldiTransform == null)
		{
			yield break;
		}
		NavMeshAgent agent = baldiTransform.GetComponent<NavMeshAgent>();
		BaldiScript component = baldiTransform.GetComponent<BaldiScript>();
		if (component != null)
		{
			component.coolDown = 1.5f;
		}
		float groundY = baldiTransform.position.y;
		Vector3 pushDir = baldiTransform.position - base.transform.position;
		pushDir.y = 0f;
		pushDir = ((pushDir.sqrMagnitude > 0.001f) ? pushDir.normalized : base.transform.forward);
		float pushedSoFar = 0f;
		while (pushedSoFar < knockbackDistance)
		{
			float num = knockbackSlideSpeed * Time.deltaTime;
			if (!Physics.Raycast(baldiTransform.position + Vector3.up * 2f, pushDir, num + 1.5f, -1, QueryTriggerInteraction.Ignore))
			{
				if (agent != null && agent.enabled)
				{
					agent.Move(pushDir * num);
				}
				else
				{
					baldiTransform.position += pushDir * num;
				}
				Vector3 position = baldiTransform.position;
				position.y = groundY;
				baldiTransform.position = position;
				pushedSoFar += num;
				yield return null;
				continue;
			}
			break;
		}
	}

	private void SetOverlayAlpha(float a)
	{
		if (!(shieldOverlay == null))
		{
			Color color = shieldOverlay.color;
			color.a = a;
			shieldOverlay.color = color;
		}
	}
}
