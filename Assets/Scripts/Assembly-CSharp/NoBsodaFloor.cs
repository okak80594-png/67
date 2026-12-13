using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NoBsodaFloor : MonoBehaviour
{
	[Header("Drag your Red TMP Warning Text here")]
	public TMP_Text warningText;

	[Header("Timing")]
	public float messageDuration = 1f;

	public float fadeDuration = 0.5f;

	[Header("Messages")]
	public string schoolMessage = "YOU CANT DO THE ALEPH THREE METHOD.";

	public string raigMessage = "not anymore";

	public string raigSceneName = "RAIG";

	[Header("Appear Sound")]
	public AudioSource audioSource;

	public AudioClip appearSound;

	private static TMP_Text sharedText;

	private static float timer;

	private static float fadeTimer;

	private static bool fading;

	private static NoBsodaFloor owner;

	private void Awake()
	{
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
		}
		if (warningText != null && owner == null)
		{
			owner = this;
			sharedText = warningText;
			sharedText.text = GetWarningMessage();
			sharedText.color = Color.red;
			sharedText.gameObject.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		if (owner == this)
		{
			owner = null;
			sharedText = null;
			timer = 0f;
			fadeTimer = 0f;
			fading = false;
		}
	}

	private void Update()
	{
		if (owner != this || sharedText == null)
		{
			return;
		}
		if (timer > 0f)
		{
			timer -= Time.unscaledDeltaTime;
			if (timer <= 0f)
			{
				fading = true;
				fadeTimer = fadeDuration;
			}
		}
		else if (fading)
		{
			fadeTimer -= Time.unscaledDeltaTime;
			float a = ((fadeDuration > 0f) ? Mathf.Clamp01(fadeTimer / fadeDuration) : 0f);
			Color color = sharedText.color;
			color.a = a;
			sharedText.color = color;
			if (fadeTimer <= 0f)
			{
				sharedText.gameObject.SetActive(value: false);
				fading = false;
			}
		}
	}

	private void ShowWarning(string message)
	{
		if (!(sharedText == null))
		{
			sharedText.text = message;
			sharedText.color = Color.red;
			sharedText.gameObject.SetActive(value: true);
			timer = messageDuration;
			fadeTimer = 0f;
			fading = false;
			if (audioSource == null)
			{
				audioSource = GetComponent<AudioSource>();
			}
			if (audioSource != null && appearSound != null)
			{
				audioSource.PlayOneShot(appearSound);
			}
		}
	}

	public string GetWarningMessage()
	{
		string text = SceneManager.GetActiveScene().name;
		string text2 = PlayerPrefs.GetString("CurrentMode", "");
		if (text.IndexOf(raigSceneName, StringComparison.OrdinalIgnoreCase) < 0 && text2.IndexOf("raig", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return schoolMessage;
		}
		return raigMessage;
	}

	public static bool IsPlayerOnBlockedFloor(Transform player)
	{
		if (Physics.Raycast(player.position + Vector3.up * 1f, Vector3.down, out var hitInfo, 10f))
		{
			NoBsodaFloor noBsodaFloor = hitInfo.collider.GetComponent<NoBsodaFloor>();
			if (noBsodaFloor == null)
			{
				noBsodaFloor = hitInfo.collider.GetComponentInParent<NoBsodaFloor>();
			}
			if (noBsodaFloor != null)
			{
				noBsodaFloor.ShowWarning(noBsodaFloor.GetWarningMessage());
				return true;
			}
		}
		return false;
	}
}
