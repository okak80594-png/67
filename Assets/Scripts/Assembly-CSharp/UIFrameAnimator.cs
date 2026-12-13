using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIFrameAnimator : MonoBehaviour
{
	[Header("Target - assign one")]
	public Image targetImage;

	public RawImage targetRawImage;

	[Header("Animation")]
	public Sprite[] sprites;

	[Min(0.01f)]
	public float frameDelay = 0.1f;

	public bool loop = true;

	public bool playOnEnable = true;

	public bool useUnscaledTime = true;

	private Coroutine animationRoutine;

	private void OnEnable()
	{
		if (playOnEnable)
		{
			Play();
		}
	}

	private void OnDisable()
	{
		StopAnimation();
	}

	public void Play()
	{
		StopAnimation();
		if (sprites == null || sprites.Length == 0)
		{
			Debug.LogWarning("UIFrameAnimator: Add sprites to the Sprites list.", this);
		}
		else if (targetImage == null && targetRawImage == null)
		{
			Debug.LogWarning("UIFrameAnimator: Assign an Image or RawImage.", this);
		}
		else
		{
			animationRoutine = StartCoroutine(Animate());
		}
	}

	public void StopAnimation()
	{
		if (animationRoutine != null)
		{
			StopCoroutine(animationRoutine);
			animationRoutine = null;
		}
	}

	private IEnumerator Animate()
	{
		do
		{
			for (int i = 0; i < sprites.Length; i++)
			{
				Sprite sprite = sprites[i];
				if (sprite != null)
				{
					if (targetImage != null)
					{
						targetImage.sprite = sprite;
					}
					else
					{
						targetRawImage.texture = sprite.texture;
						Rect textureRect = sprite.textureRect;
						Texture texture = sprite.texture;
						targetRawImage.uvRect = new Rect(textureRect.x / (float)texture.width, textureRect.y / (float)texture.height, textureRect.width / (float)texture.width, textureRect.height / (float)texture.height);
					}
				}
				float timer = Mathf.Max(0.01f, frameDelay);
				while (timer > 0f)
				{
					timer -= (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
					yield return null;
				}
			}
		}
		while (loop);
		animationRoutine = null;
	}
}
