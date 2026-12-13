using UnityEngine;
using UnityEngine.UI;

public class BaldiXrayTracker : MonoBehaviour
{
	[Header("References")]
	public GameControllerScript gc;

	public BaldiScript baldi;

	public SpriteRenderer baldiSprite;

	public Camera playerCamera;

	[Header("Distance Scale Settings")]
	public Vector3 worldOffset = Vector3.zero;

	public Vector3 closeScale = new Vector3(1.3f, 1f, 1f);

	public Vector3 farScale = new Vector3(0.7f, 0.5f, 0.5f);

	public float closeDistance = 20f;

	public float farDistance = 120f;

	[Header("Visibility & Fading")]
	public float maxDistance = 300f;

	public float fadeOutSpeed = 8f;

	public float fadeInSpeed = 2.5f;

	private Image xrayImage;

	private RectTransform rectTransform;

	private float currentAlpha;

	private void Start()
	{
		xrayImage = GetComponent<Image>();
		rectTransform = GetComponent<RectTransform>();
		rectTransform.localScale = farScale;
		SetAlpha(0f);
	}

	private void Update()
	{
		if (gc == null || baldi == null || playerCamera == null)
		{
			return;
		}
		if (gc.notebooks < 3 || !baldi.gameObject.activeInHierarchy)
		{
			currentAlpha = 0f;
			SetAlpha(0f);
			return;
		}
		if (baldiSprite != null && baldiSprite.sprite != null)
		{
			xrayImage.sprite = baldiSprite.sprite;
		}
		Vector3 vector = baldi.transform.position + worldOffset;
		Vector3 position = playerCamera.WorldToScreenPoint(vector);
		float num = Vector3.Distance(playerCamera.transform.position, vector);
		if (position.z <= 0f || num > maxDistance)
		{
			SetAlpha(0f);
			return;
		}
		rectTransform.position = position;
		float t = Mathf.InverseLerp(closeDistance, farDistance, num);
		rectTransform.localScale = Vector3.Lerp(closeScale, farScale, t);
		float target = (baldi.db ? 0f : 1f);
		float num2 = (baldi.db ? fadeOutSpeed : fadeInSpeed);
		currentAlpha = Mathf.MoveTowards(currentAlpha, target, num2 * Time.deltaTime);
		SetAlpha(currentAlpha);
	}

	private void SetAlpha(float a)
	{
		Color color = xrayImage.color;
		color.a = a;
		xrayImage.color = color;
	}
}
