using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class Notebook144Event : MonoBehaviour
{
	[Header("Core References")]
	public GameControllerScript gc;

	public Camera mainCamera;

	[Header("Audio Setup")]
	public AudioSource spoopMusicSource;

	public AudioClip newSpoopMusic;

	[Header("Visuals & Objects")]
	public Image whiteFlashImage;

	public GameObject baldiSpriteObject;

	public GameObject mad28Object;

	[Header("BSODA Speed Setup")]
	public float newBsodaSpeed = 14f;

	[Header("Skybox & Camera Effects")]
	public float skyboxRotationSpeed = 15f;

	public float startFov = 75f;

	public float targetFov = 90f;

	public float fovTransitionDuration = 2f;

	public float colorLoopSpeed = 1.5f;

	private bool eventTriggered;

	private bool effectsActive;

	private float originalBsodaSpeed = -1f;

	private MonoBehaviour bsodaScriptRef;

	private CameraScript camScript;

	private void Start()
	{
		if (mainCamera != null)
		{
			camScript = mainCamera.GetComponent<CameraScript>();
		}
		if (whiteFlashImage != null)
		{
			Color color = whiteFlashImage.color;
			color.a = 0f;
			whiteFlashImage.color = color;
			whiteFlashImage.gameObject.SetActive(value: false);
		}
		if (mad28Object != null)
		{
			mad28Object.SetActive(value: false);
		}
		if (!(gc != null) || !(gc.bsodaSpray != null))
		{
			return;
		}
		bsodaScriptRef = gc.bsodaSpray.GetComponent("BsodaSparyScript") as MonoBehaviour;
		if (bsodaScriptRef == null)
		{
			bsodaScriptRef = gc.bsodaSpray.GetComponent("BsodaSprayScript") as MonoBehaviour;
		}
		if (bsodaScriptRef != null)
		{
			FieldInfo field = bsodaScriptRef.GetType().GetField("speed", BindingFlags.Instance | BindingFlags.Public);
			if (field != null)
			{
				originalBsodaSpeed = (float)field.GetValue(bsodaScriptRef);
			}
		}
	}

	private void Update()
	{
		if (!eventTriggered && gc != null && gc.notebooks >= 144)
		{
			eventTriggered = true;
			StartCoroutine(Execute144Sequence());
		}
		if (effectsActive)
		{
			if (RenderSettings.skybox != null && RenderSettings.skybox.HasProperty("_Rotation"))
			{
				RenderSettings.skybox.SetFloat("_Rotation", Time.time * skyboxRotationSpeed);
			}
			if (mainCamera != null)
			{
				float t = Mathf.PingPong(Time.time * colorLoopSpeed, 1f);
				Color color = Color.Lerp(Color.cyan, Color.blue, t);
				mainCamera.backgroundColor = color;
				RenderSettings.fogColor = color;
			}
		}
	}

	private IEnumerator Execute144Sequence()
	{
		if (spoopMusicSource != null && newSpoopMusic != null)
		{
			spoopMusicSource.Stop();
			spoopMusicSource.clip = newSpoopMusic;
			spoopMusicSource.loop = true;
			spoopMusicSource.Play();
		}
		yield return new WaitForSeconds(5f);
		if (whiteFlashImage != null)
		{
			whiteFlashImage.gameObject.SetActive(value: true);
			Color color = whiteFlashImage.color;
			color.a = 1f;
			whiteFlashImage.color = color;
		}
		GameObject[] array = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		foreach (GameObject gameObject in array)
		{
			if (gameObject != null && gameObject.name == "Ceiling")
			{
				gameObject.SetActive(value: false);
			}
		}
		if (baldiSpriteObject != null)
		{
			baldiSpriteObject.SetActive(value: false);
		}
		if (mad28Object != null)
		{
			mad28Object.SetActive(value: true);
		}
		SetBsodaSpeed(newBsodaSpeed);
		if (mainCamera != null)
		{
			mainCamera.clearFlags = CameraClearFlags.Skybox;
			mainCamera.fieldOfView = startFov;
		}
		effectsActive = true;
		float elapsed = 0f;
		while (elapsed < fovTransitionDuration)
		{
			elapsed += Time.deltaTime;
			float t = Mathf.Clamp01(elapsed / fovTransitionDuration);
			if (whiteFlashImage != null)
			{
				Color color2 = whiteFlashImage.color;
				color2.a = Mathf.Lerp(1f, 0f, t);
				whiteFlashImage.color = color2;
			}
			if (mainCamera != null)
			{
				float num = Mathf.Lerp(startFov, targetFov, t);
				mainCamera.fieldOfView = num;
				UpdateCameraScriptFov(num);
			}
			yield return null;
		}
		if (whiteFlashImage != null)
		{
			whiteFlashImage.gameObject.SetActive(value: false);
		}
		if (mainCamera != null)
		{
			mainCamera.fieldOfView = targetFov;
			UpdateCameraScriptFov(targetFov);
		}
	}

	private void UpdateCameraScriptFov(float newFov)
	{
		if (camScript == null)
		{
			return;
		}
		try
		{
			FieldInfo field = camScript.GetType().GetField("originalFov", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(camScript, newFov);
			}
		}
		catch
		{
		}
	}

	private void SetBsodaSpeed(float speedValue)
	{
		if (bsodaScriptRef == null)
		{
			return;
		}
		try
		{
			FieldInfo field = bsodaScriptRef.GetType().GetField("speed", BindingFlags.Instance | BindingFlags.Public);
			if (field != null)
			{
				field.SetValue(bsodaScriptRef, speedValue);
			}
		}
		catch
		{
		}
	}

	private void OnDestroy()
	{
		if (originalBsodaSpeed > 0f)
		{
			SetBsodaSpeed(originalBsodaSpeed);
		}
	}
}
