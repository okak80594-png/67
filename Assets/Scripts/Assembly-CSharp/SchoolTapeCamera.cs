using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(500)]
public sealed class SchoolTapeCamera : MonoBehaviour
{
	[Header("Drag these in")]
	public Shader schoolShader;

	public Light flashlight;

	[Header("Analog tape")]
	[Range(0f, 0.3f)]
	public float grain = 0.055f;

	[Range(0f, 0.4f)]
	public float scanlines = 0.09f;

	[Range(0f, 5f)]
	public float rgbSplitPixels = 0.9f;

	[Range(0f, 0.8f)]
	public float vignette = 0.16f;

	[Tooltip("Chance of a tracking tear per 1/8 second. Zero turns tears off.")]
	[Range(0f, 1f)]
	public float tearChance = 0.035f;

	[Range(0f, 60f)]
	public float tearPixels = 14f;

	[Header("Walking camera")]
	[Min(0f)]
	public float bobHeight = 0.075f;

	[Min(0f)]
	public float tiltDegrees = 1.8f;

	[Min(0.1f)]
	public float stepsPerSecond = 1.9f;

	[Min(0.1f)]
	public float fullBobSpeed = 16f;

	[Min(0.1f)]
	public float movementResponse = 10f;

	[Header("Notebook pickup shake")]
	[Min(0f)]
	public float bookDegrees = 0.95f;

	[Min(0f)]
	public float bookSeconds = 0.32f;

	[Min(0.1f)]
	public float bookShakeSpeed = 16f;

	[Min(0.1f)]
	public float bookFadePower = 1.5f;

	[Header("Baldi proximity shake")]
	public bool onlyAfterTapeCut = true;

	[Min(0.1f)]
	public float baldiRadius = 35f;

	[Min(0f)]
	public float baldiDegrees = 1.6f;

	[Min(0.1f)]
	public float baldiShakeSpeed = 8f;

	[Header("Flash and zoom")]
	[Range(0f, 1f)]
	public float flashPeak = 0.8f;

	[Min(0f)]
	public float flashSeconds = 0.24f;

	[Min(0.1f)]
	public float flashFadePower = 1.4f;

	[Min(0f)]
	public float zoomKickSeconds = 0.65f;

	[Min(0.1f)]
	public float zoomFadePower = 1.6f;

	[Range(0f, 0.2f)]
	public float zoomKick = 0.065f;

	[Range(0f, 0.1f)]
	public float movingZoom = 0.024f;

	[Range(0f, 1f)]
	public float motionBlur = 0.45f;

	[Range(0f, 5f)]
	public float sideBlurPixels = 1.5f;

	[Header("Flashlight follow")]
	public Vector3 flashlightGrip = new Vector3(0.16f, -0.13f, 0.08f);

	[Min(0.1f)]
	public float flashlightResponse = 13f;

	private Camera cam;

	private Material fx;

	private RenderTexture beamCookie;

	private Transform player;

	private Behaviour chasingBaldi;

	private Vector3 lastPlayerPos;

	private Vector3 velocity;

	private Vector3 viewOffset;

	private Vector3 savedPos;

	private Quaternion viewRotation = Quaternion.identity;

	private Quaternion savedRotation;

	private float stride;

	private float cutAt;

	private float blurReferenceSpeed = 75f;

	private float lastBookAt = float.NegativeInfinity;

	private bool cut;

	private bool usingVectors;

	private bool poseApplied;

	private void Awake()
	{
		cam = GetComponent<Camera>();
		if ((bool)schoolShader && schoolShader.isSupported)
		{
			fx = new Material(schoolShader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		else
		{
			Debug.LogWarning("SchoolTapeCamera: assign the SchoolTape shader.", this);
		}
	}

	public void Track(Transform playerTransform, Behaviour baldiAI)
	{
		player = playerTransform;
		chasingBaldi = baldiAI;
		if ((bool)player)
		{
			lastPlayerPos = player.position;
		}
		velocity = Vector3.zero;
	}

	private void Start()
	{
		if ((bool)flashlight)
		{
			flashlight.transform.SetPositionAndRotation(base.transform.position + base.transform.rotation * flashlightGrip, base.transform.rotation);
			if ((bool)fx && !flashlight.cookie)
			{
				beamCookie = new RenderTexture(128, 128, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
				{
					name = "School flashlight beam",
					wrapMode = TextureWrapMode.Clamp,
					filterMode = FilterMode.Bilinear
				};
				PaintBeam();
				flashlight.cookie = beamCookie;
			}
		}
	}

	private void PaintBeam()
	{
		RenderTexture active = RenderTexture.active;
		beamCookie.Create();
		Graphics.Blit(Texture2D.whiteTexture, beamCookie, fx, 2);
		RenderTexture.active = active;
	}

	public void NotebookKick()
	{
		lastBookAt = Time.time;
	}

	public void CutTape(float newRunSpeed)
	{
		if (!cut)
		{
			cut = true;
			cutAt = Time.time;
			blurReferenceSpeed = Mathf.Max(1f, newRunSpeed);
			usingVectors = SystemInfo.supportsMotionVectors;
			if (usingVectors)
			{
				GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
			}
		}
	}

	private static float Fade(float age, float duration, float power)
	{
		if (duration <= 0f || age < 0f || age >= duration)
		{
			return 0f;
		}
		return Mathf.Pow(1f - age / duration, power);
	}

	private static Vector2 Shake(float t)
	{
		return 2f * new Vector2(Mathf.PerlinNoise(t, 3.71f) - 0.5f, Mathf.PerlinNoise(8.29f, t) - 0.5f);
	}

	private void LateUpdate()
	{
		float deltaTime = Time.deltaTime;
		float time = Time.time;
		if ((bool)player)
		{
			Vector3 vector = player.position - lastPlayerPos;
			lastPlayerPos = player.position;
			vector.y = 0f;
			if (deltaTime > 0f)
			{
				Vector3 b = ((vector.magnitude > Mathf.Max(5f, 140f * deltaTime)) ? Vector3.zero : (vector / deltaTime));
				float t = 1f - Mathf.Exp((0f - movementResponse) * deltaTime);
				velocity = Vector3.Lerp(velocity, b, t);
			}
		}
		float num = Mathf.Clamp01(velocity.magnitude / fullBobSpeed);
		float num2 = Mathf.Clamp(Vector3.Dot(velocity, base.transform.right) / fullBobSpeed, -1f, 1f);
		stride = Mathf.Repeat(stride + deltaTime * stepsPerSecond * 2f * MathF.PI * num, MathF.PI * 4f);
		float num3 = Mathf.Sin(stride * 0.5f);
		viewOffset = new Vector3(num3 * 0.45f, Mathf.Sin(stride), 0f) * (bobHeight * num);
		float num4 = bookDegrees * Fade(time - lastBookAt, bookSeconds, bookFadePower);
		Vector2 vector2 = Shake(time * bookShakeSpeed) * num4;
		if ((cut || !onlyAfterTapeCut) && (bool)player && (bool)chasingBaldi && chasingBaldi.isActiveAndEnabled)
		{
			float num5 = Vector3.Distance(player.position, chasingBaldi.transform.position);
			float num6 = Mathf.Clamp01(1f - num5 / baldiRadius);
			vector2 += Shake(time * baldiShakeSpeed + 31f) * (baldiDegrees * num6 * num6);
		}
		float num7 = tiltDegrees * (0f - num2 + 0.15f * num3 * num);
		viewRotation = Quaternion.Euler(vector2.y, vector2.x * 0.5f, num7 + vector2.x * 0.5f);
		if ((bool)flashlight)
		{
			if ((bool)beamCookie && !beamCookie.IsCreated())
			{
				PaintBeam();
			}
			Quaternion quaternion = base.transform.rotation * viewRotation;
			Vector3 vector3 = base.transform.position + base.transform.rotation * viewOffset + quaternion * flashlightGrip;
			Transform transform = flashlight.transform;
			float num8 = 1f - Mathf.Exp((0f - flashlightResponse) * deltaTime);
			Vector3 vector4 = Vector3.ClampMagnitude((transform.position - vector3) * (1f - num8), 0.25f);
			transform.SetPositionAndRotation(vector3 + vector4, Quaternion.Slerp(transform.rotation, quaternion, num8));
		}
	}

	private void OnPreCull()
	{
		if (!poseApplied)
		{
			savedPos = base.transform.position;
			savedRotation = base.transform.rotation;
			poseApplied = true;
			base.transform.SetPositionAndRotation(savedPos + savedRotation * viewOffset, savedRotation * viewRotation);
		}
	}

	private void RestorePose()
	{
		if (poseApplied)
		{
			base.transform.SetPositionAndRotation(savedPos, savedRotation);
			poseApplied = false;
		}
	}

	private void OnPostRender()
	{
		RestorePose();
	}

	private void OnDisable()
	{
		RestorePose();
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dst)
	{
		if (!fx)
		{
			Graphics.Blit(src, dst);
			return;
		}
		if (!cut)
		{
			fx.SetVector("_Tape", new Vector4(grain, scanlines, rgbSplitPixels, vignette));
			fx.SetVector("_Track", new Vector4(tearChance, tearPixels, Time.timeSinceLevelLoad, 0f));
			Graphics.Blit(src, dst, fx, 0);
			return;
		}
		float num = Time.time - cutAt;
		float w = flashPeak * Fade(num, flashSeconds, flashFadePower);
		float num2 = num - flashSeconds;
		float num3 = Mathf.Clamp01(num2 / 0.06f);
		float num4 = zoomKick * Fade(num2, zoomKickSeconds, zoomFadePower);
		float num5 = movingZoom * Mathf.Clamp01(velocity.magnitude / blurReferenceSpeed);
		fx.SetVector("_Rush", new Vector4((num4 + num5) * num3, sideBlurPixels * num3, usingVectors ? (motionBlur * num3) : 0f, w));
		Graphics.Blit(src, dst, fx, 1);
	}

	private void OnDestroy()
	{
		if ((bool)beamCookie)
		{
			if ((bool)flashlight && flashlight.cookie == beamCookie)
			{
				flashlight.cookie = null;
			}
			beamCookie.Release();
			UnityEngine.Object.Destroy(beamCookie);
		}
		if ((bool)fx)
		{
			UnityEngine.Object.Destroy(fx);
		}
	}
}
