using UnityEngine;

public class ZoomToAudio : MonoBehaviour
{
	public GameObject targetObject;

	public float minFOV = 20f;

	public float maxFOV = 100f;

	public float zoomSpeed = 10f;

	private Camera cam;

	private AudioSource audioSource;

	private void Start()
	{
		cam = GetComponent<Camera>();
		audioSource = targetObject.GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (targetObject.activeSelf && audioSource.isPlaying)
		{
			float audioLevel = GetAudioLevel();
			float b = Mathf.Lerp(minFOV, maxFOV, audioLevel);
			cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, b, zoomSpeed * Time.deltaTime);
		}
	}

	private float GetAudioLevel()
	{
		float[] array = new float[256];
		audioSource.GetSpectrumData(array, 0, FFTWindow.Rectangular);
		float num = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			num += array[i];
		}
		return Mathf.Clamp01(Mathf.Sqrt(num / (float)array.Length) * 10f);
	}
}
