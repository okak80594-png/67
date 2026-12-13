using UnityEngine;

public class HideText : MonoBehaviour
{
	public GameObject text;

	private void OnEnable()
	{
		Invoke("Hide", 1f);
	}

	private void Hide()
	{
		text.SetActive(value: false);
	}
}
