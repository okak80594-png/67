using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class AnalogHorrorEffect : MonoBehaviour
{
	public Shader analogShader;

	private Material analogMaterial;

	[Header("1. Grayscale & Exposure")]
	[Range(0f, 1f)]
	public float grayscale = 1f;

	[Range(0.5f, 4f)]
	public float contrast = 1.85f;

	[Range(-0.5f, 0.5f)]
	public float brightness = -0.05f;

	[Range(2f, 64f)]
	public float posterizeLevels = 18f;

	public Color horrorTint = new Color(0.92f, 0.92f, 0.96f, 1f);

	[Header("2. VHS Static & Scanlines")]
	[Range(0f, 1f)]
	public float noiseIntensity = 0.18f;

	[Range(0f, 1f)]
	public float scanlineIntensity = 0.35f;

	[Range(50f, 1000f)]
	public float scanlineCount = 320f;

	[Range(-20f, 20f)]
	public float scanlineSpeed = 3f;

	[Header("3. CRT Lens & Vignette")]
	[Range(0f, 3f)]
	public float vignetteIntensity = 1.35f;

	[Range(0.1f, 2f)]
	public float vignetteSmoothness = 0.65f;

	[Range(0f, 0.5f)]
	public float crtCurvature = 0.06f;

	[Header("4. VHS Glitches & Tape Damage")]
	[Range(0f, 0.03f)]
	public float chromaticAberration = 0.004f;

	[Range(0f, 0.05f)]
	public float vhsJitterStrength = 0.006f;

	[Range(0f, 0.3f)]
	public float tapeFlickerStrength = 0.03f;

	[Range(1f, 60f)]
	public float tapeFlickerSpeed = 18f;

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (analogShader == null)
		{
			analogShader = Shader.Find("Hidden/AnalogHorror");
		}
		if (analogShader == null)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (analogMaterial == null)
		{
			analogMaterial = new Material(analogShader);
			analogMaterial.hideFlags = HideFlags.HideAndDontSave;
		}
		analogMaterial.SetFloat("_Grayscale", grayscale);
		analogMaterial.SetFloat("_Contrast", contrast);
		analogMaterial.SetFloat("_Brightness", brightness);
		analogMaterial.SetFloat("_PosterizeLevels", posterizeLevels);
		analogMaterial.SetColor("_TintColor", horrorTint);
		analogMaterial.SetFloat("_NoiseIntensity", noiseIntensity);
		analogMaterial.SetFloat("_ScanlineIntensity", scanlineIntensity);
		analogMaterial.SetFloat("_ScanlineCount", scanlineCount);
		analogMaterial.SetFloat("_ScanlineSpeed", scanlineSpeed);
		analogMaterial.SetFloat("_VignetteIntensity", vignetteIntensity);
		analogMaterial.SetFloat("_VignetteSmoothness", vignetteSmoothness);
		analogMaterial.SetFloat("_Curvature", crtCurvature);
		analogMaterial.SetFloat("_ChromaticAberration", chromaticAberration);
		analogMaterial.SetFloat("_JitterStrength", vhsJitterStrength);
		analogMaterial.SetFloat("_FlickerStrength", tapeFlickerStrength);
		analogMaterial.SetFloat("_FlickerSpeed", tapeFlickerSpeed);
		Graphics.Blit(source, destination, analogMaterial);
	}

	private void OnDisable()
	{
		if (analogMaterial != null)
		{
			Object.DestroyImmediate(analogMaterial);
		}
	}
}
