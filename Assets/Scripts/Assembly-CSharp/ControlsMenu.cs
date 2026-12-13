using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlsMenu : MonoBehaviour
{
	[SerializeField]
	private Scrollbar Scroll;

	[Header("Texts References")]
	[SerializeField]
	private TMP_Text counterText;

	[SerializeField]
	private TMP_Text[] buttonTexts;

	[SerializeField]
	private TMP_Text[] labelTexts;

	[Header("UI Panels")]
	[SerializeField]
	private GameObject panel;

	[SerializeField]
	private GameObject changeKeyConfirmationPanel;

	[SerializeField]
	private GameObject resetConfirmationPanel;

	[Header("Settings")]
	[SerializeField]
	private float showTime;

	[SerializeField]
	private int currentClick;

	private void OnEnable()
	{
		showTime = 0f;
		UpdateAllTexts();
	}

	private void Update()
	{
		HandleRebindCountdown();
	}

	private void HandleRebindCountdown()
	{
		if (showTime > 0f)
		{
			counterText.text = string.Format("Press a key to assign to this action. \n\n\n\n\n\n\n\n <b>{1}", labelTexts[currentClick].text, Mathf.CeilToInt(showTime).ToString());
			if (Input.GetMouseButtonDown(0))
			{
				ApplyNewBinding(KeyCode.Mouse0);
			}
			else if (Input.GetMouseButtonDown(1))
			{
				ApplyNewBinding(KeyCode.Mouse1);
			}
			foreach (KeyCode value in Enum.GetValues(typeof(KeyCode)))
			{
				if (Input.GetKeyDown(value) && !value.ToString().Contains("Mouse"))
				{
					ApplyNewBinding(value);
				}
			}
			showTime -= Time.unscaledDeltaTime;
		}
		else if (panel.activeSelf)
		{
			panel.SetActive(value: false);
			Button[] array = UnityEngine.Object.FindObjectsOfType<Button>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].interactable = true;
			}
			Scroll.interactable = true;
		}
	}

	private void ApplyNewBinding(KeyCode key)
	{
		showTime = 0f;
		Singleton<InputManager>.Instance.Modifiy((InputAction)currentClick, key);
		Singleton<InputManager>.Instance.Save("DoNotShip");
		Debug.Log(labelTexts[currentClick].text + " setting has been changed to " + key);
		UpdateAllTexts();
	}

	public void UpdateAllTexts()
	{
		for (int i = 0; i < buttonTexts.Length; i++)
		{
			KeyCode keyCode = Singleton<InputManager>.Instance.KeyboardMapping[(InputAction)i];
			buttonTexts[i].text = keyCode.ToString();
		}
	}

	public void ShowScreen(int num)
	{
		currentClick = num;
		changeKeyConfirmationPanel.SetActive(value: true);
		Button[] array = UnityEngine.Object.FindObjectsOfType<Button>();
		foreach (Button button in array)
		{
			if (button.transform.parent != changeKeyConfirmationPanel.transform)
			{
				button.interactable = false;
			}
			Scroll.interactable = false;
		}
	}

	public void ShowResetConfirmation()
	{
		resetConfirmationPanel.SetActive(value: true);
		Button[] array = UnityEngine.Object.FindObjectsOfType<Button>();
		foreach (Button button in array)
		{
			if (button.transform.parent != resetConfirmationPanel.transform)
			{
				button.interactable = false;
			}
			Scroll.interactable = false;
		}
	}

	public void ConfirmRebind()
	{
		changeKeyConfirmationPanel.SetActive(value: false);
		panel.SetActive(value: true);
		showTime = 5f;
	}

	public void ConfirmReset()
	{
		resetConfirmationPanel.SetActive(value: false);
		SetDefaults();
		Button[] array = UnityEngine.Object.FindObjectsOfType<Button>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].interactable = true;
		}
		Scroll.interactable = true;
	}

	public void CancelRebind()
	{
		changeKeyConfirmationPanel.SetActive(value: false);
		Button[] array = UnityEngine.Object.FindObjectsOfType<Button>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].interactable = true;
		}
		Scroll.interactable = true;
	}

	public void CancelReset()
	{
		resetConfirmationPanel.SetActive(value: false);
		Button[] array = UnityEngine.Object.FindObjectsOfType<Button>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].interactable = true;
		}
		Scroll.interactable = true;
	}

	public void SetDefaults()
	{
		Singleton<InputManager>.Instance.SetDefaults();
		Singleton<InputManager>.Instance.Save("DoNotShip");
		UpdateAllTexts();
	}
}
