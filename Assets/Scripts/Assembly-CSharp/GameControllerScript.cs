using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControllerScript : MonoBehaviour
{
	public CursorControllerScript cursorController;

	public PlayerScript player;

	public Transform playerTransform;

	public CharacterController playerCharacter;

	public Collider playerCollider;

	public AILocationSelectorScript AILocationSelector;

	public Transform cameraTransform;

	public Camera playerCamera;

	public EntranceScript entrance_0;

	public EntranceScript entrance_1;

	public EntranceScript entrance_2;

	public EntranceScript entrance_3;

	public BaldiScript baldiScrpt;

	public AudioClip aud_Prize;

	public AudioClip aud_PrizeMobile;

	public AudioClip aud_AllNotebooks;

	public AudioClip aud_Teleport;

	public GameObject crafters;

	public List<GameObject> ObjectsToEnable = new List<GameObject>();

	public List<GameObject> ObjectsToDisable = new List<GameObject>();

	public PlaytimeScript playtimeScript;

	public FirstPrizeScript firstPrizeScript;

	public AudioSource tutorBaldi;

	public RectTransform boots;

	public string mode;

	public int notebooks;

	public GameObject[] notebookPickups;

	public int failedNotebooks;

	public bool spoopMode;

	public bool finaleMode;

	public bool debugMode;

	public bool mouseLocked;

	public int exitsReached;

	public int itemSelected;

	public int[] item = new int[3];

	public RawImage[] itemSlot = new RawImage[3];

	private string[] itemNames = new string[12]
	{
		"Nothing", "Energy flavored Zesty Bar", "Yellow Door Lock", "Principal's Keys", "BSODA", "Quarter", "Baldi Anti Hearing and Disorienting Tape", "Alarm Clock", "WD-NoSquee (Door Type)", "Safety Scissors",
		"Big Ol' Boots", "Teleportation Teleporter"
	};

	public TMP_Text itemText;

	public Texture[] itemTextures = new Texture[12];

	public GameObject bsodaSpray;

	public GameObject alarmClock;

	public TMP_Text notebookCount;

	public GameObject pauseMenu;

	public string ExitGameScene;

	public GameObject highScoreText;

	public GameObject warning;

	public GameObject reticle;

	public RectTransform itemSelect;

	public string GameOverScene;

	public AudioClip aud_Soda;

	public AudioClip aud_Spray;

	public AudioClip aud_buzz;

	public AudioClip aud_Hang;

	public AudioClip aud_MachineQuiet;

	public AudioClip aud_MachineStart;

	public AudioClip aud_MachineRev;

	public AudioClip aud_MachineLoop;

	public AudioClip aud_Switch;

	public AudioSource schoolMusic;

	public AudioSource learnMusic;

	public AudioSource spoopMusic;

	public AudioSource spoopMusicReal;

	public GameObject text;

	public AudioClip aud_number;

	[Header("Third notebook event")]
	[Tooltip("Optional. Leave empty to use SchoolTapeCamera on Player Camera.")]
	[SerializeField]
	private SchoolTapeCamera schoolTape;

	[SerializeField]
	[Min(0f)]
	private float thirdNotebookDelay = 27f;

	[SerializeField]
	[Min(0f)]
	private float walkAfterCut = 60f;

	[SerializeField]
	[Min(0f)]
	private float runAfterCut = 75f;

	public float spoopMusicRealDelay = 27f;

	[Tooltip("Count time spent in the Think Pad or pause menu. If time runs out there, show the flash when the player returns.")]
	[SerializeField]
	private bool countTimeWhilePaused;

	[Header("Red item selection square")]
	[Tooltip("Moves the square by this much in all three slots.")]
	[SerializeField]
	private Vector3 selectorOffset = Vector3.zero;

	[SerializeField]
	private Vector3 slot1Position = new Vector3(-80f, 0f, 0f);

	[SerializeField]
	private Vector3 slot2Position = new Vector3(-40f, 0f, 0f);

	[SerializeField]
	private Vector3 slot3Position = new Vector3(0f, 0f, 0f);

	private AudioSource audioDevice;

	private int cullingMask;

	private bool flipped;

	private bool gamePaused;

	public bool IsPaused => gamePaused;

	private bool learningActive;

	private bool tapeCutQueued;

	private float gameOverDelay;

	public GameObject[] bsodaPickups;

	private float bsodaRespawnTimer = 50f;

	private void Start()
	{
		cullingMask = playerCamera.cullingMask;
		audioDevice = GetComponent<AudioSource>();
		mode = PlayerPrefs.GetString("CurrentMode");
		if (mode == "endless")
		{
			baldiScrpt.endless = true;
		}
		if (!schoolTape)
		{
			schoolTape = playerCamera.GetComponent<SchoolTapeCamera>();
		}
		if ((bool)schoolTape && (bool)player)
		{
			Transform transform = (playerTransform ? playerTransform : player.transform);
			schoolTape.Track(transform, baldiScrpt);
		}
		schoolMusic.Play();
		LockMouse();
		UpdateNotebookCount();
		itemSelected = 0;
		UpdateItemSelection();
		gameOverDelay = 0.5f;
	}

	public void CollectNotebook()
	{
		if ((bool)audioDevice && (bool)aud_number)
		{
			audioDevice.PlayOneShot(aud_number);
		}
		if ((bool)text)
		{
			text.SetActive(value: true);
		}
		notebooks++;
		UpdateNotebookCount();
		if ((bool)schoolTape)
		{
			schoolTape.NotebookKick();
		}
		if (notebooks == 3)
		{
			ArmSchoolTapeCut();
		}
	}

	[ContextMenu("Test notebook 3 timer (Play Mode)")]
	private void ArmSchoolTapeCut()
	{
		if (Application.isPlaying && !tapeCutQueued && (bool)player && !player.gameOver && (bool)schoolTape)
		{
			tapeCutQueued = true;
			StartCoroutine(SchoolTapeCountdown());
		}
	}

	private IEnumerator SchoolTapeCountdown()
	{
		if (countTimeWhilePaused)
		{
			yield return new WaitForSecondsRealtime(thirdNotebookDelay);
		}
		else
		{
			yield return new WaitForSeconds(thirdNotebookDelay);
		}
		while ((bool)player && !player.gameOver && (learningActive || gamePaused || Time.timeScale == 0f))
		{
			yield return null;
		}
		if ((bool)player && !player.gameOver && (bool)schoolTape)
		{
			player.walkSpeed = walkAfterCut;
			player.runSpeed = runAfterCut;
			schoolTape.CutTape(runAfterCut);
		}
	}

	private void Update()
	{
		bool flag = false;
		for (int i = 0; i < bsodaPickups.Length; i++)
		{
			if (bsodaPickups[i] != null && !bsodaPickups[i].activeSelf)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			bsodaRespawnTimer -= Time.deltaTime;
			if (bsodaRespawnTimer <= 0f)
			{
				for (int j = 0; j < bsodaPickups.Length; j++)
				{
					if (bsodaPickups[j] != null && !bsodaPickups[j].activeSelf)
					{
						bsodaPickups[j].SetActive(value: true);
					}
				}
				bsodaRespawnTimer = 50f;
			}
		}
		else
		{
			bsodaRespawnTimer = 50f;
		}
		if (!learningActive)
		{
			InputManager instance = Singleton<InputManager>.Instance;
			if (instance.GetActionKey(InputAction.PauseOrCancel))
			{
				if (gamePaused)
				{
					UnpauseGame();
				}
				else
				{
					PauseGame();
				}
			}
			if (Input.GetKeyDown(KeyCode.Y) && gamePaused)
			{
				ExitGame();
			}
			else if (Input.GetKeyDown(KeyCode.N) && gamePaused)
			{
				UnpauseGame();
			}
			if (!gamePaused && Time.timeScale != 1f)
			{
				Time.timeScale = 1f;
			}
			if (instance.GetActionKey(InputAction.UseItem) && Time.timeScale != 0f)
			{
				UseItem();
			}
			if (Time.timeScale != 0f)
			{
				float axis = Input.GetAxis("Mouse ScrollWheel");
				if (axis > 0f)
				{
					DecreaseItemSelection();
				}
				else if (axis < 0f)
				{
					IncreaseItemSelection();
				}
				if (instance.GetActionKey(InputAction.Slot0))
				{
					itemSelected = 0;
					UpdateItemSelection();
				}
				else if (instance.GetActionKey(InputAction.Slot1))
				{
					itemSelected = 1;
					UpdateItemSelection();
				}
				else if (instance.GetActionKey(InputAction.Slot2))
				{
					itemSelected = 2;
					UpdateItemSelection();
				}
			}
		}
		else if (Time.timeScale != 0f)
		{
			Time.timeScale = 0f;
		}
		if (player.stamina < 0f && !warning.activeSelf)
		{
			warning.SetActive(value: true);
		}
		else if (player.stamina > 0f && warning.activeSelf)
		{
			warning.SetActive(value: false);
		}
		if (player.gameOver)
		{
			if (mode == "endless" && notebooks > PlayerPrefs.GetInt("HighBooks") && !highScoreText.activeSelf)
			{
				highScoreText.SetActive(value: true);
			}
			Time.timeScale = 0f;
			gameOverDelay -= Time.unscaledDeltaTime * 0.5f;
			playerCamera.farClipPlane = gameOverDelay * 400f;
			audioDevice.PlayOneShot(aud_buzz);
			if (gameOverDelay <= 0f)
			{
				if (mode == "endless")
				{
					if (notebooks > PlayerPrefs.GetInt("HighBooks"))
					{
						PlayerPrefs.SetInt("HighBooks", notebooks);
					}
					PlayerPrefs.SetInt("CurrentBooks", notebooks);
				}
				Time.timeScale = 1f;
				SceneManager.LoadScene(GameOverScene);
			}
		}
		if (finaleMode && !audioDevice.isPlaying && exitsReached == 3)
		{
			audioDevice.clip = aud_MachineLoop;
			audioDevice.loop = true;
			audioDevice.Play();
		}
	}

	private void UpdateNotebookCount()
	{
		notebookCount.text = ((mode == "story") ? (notebooks + "/288 Slop Mod Souls") : (notebooks + " Slop Mod Souls"));
		if (notebooks == 288 && mode == "story")
		{
			ActivateFinaleMode();
		}
	}

	public void LockMouse()
	{
		if (!learningActive)
		{
			cursorController.LockCursor();
			mouseLocked = true;
			reticle.SetActive(value: true);
		}
	}

	public void UnlockMouse()
	{
		cursorController.UnlockCursor();
		mouseLocked = false;
		reticle.SetActive(value: false);
	}

	public void PauseGame()
	{
		if (!learningActive)
		{
			UnlockMouse();
			Time.timeScale = 0f;
			gamePaused = true;
			pauseMenu.SetActive(value: true);
		}
	}

	public void ExitGame()
	{
		SceneManager.LoadScene(ExitGameScene);
	}

	public void UnpauseGame()
	{
		Time.timeScale = 1f;
		gamePaused = false;
		pauseMenu.SetActive(value: false);
		LockMouse();
	}

	public void ActivateSpoopMode()
	{
		spoopMode = true;
		entrance_0.Lower();
		entrance_1.Lower();
		entrance_2.Lower();
		entrance_3.Lower();
		ObjectsToDisable.ForEach((GameObject o) =>
		{
			o.SetActive(value: false);
		});
		ObjectsToEnable.ForEach((GameObject o) =>
		{
			o.SetActive(value: true);
		});
		schoolMusic.Stop();
		spoopMusic.Stop();
		spoopMusic.Play();
		spoopMusicReal.Stop();
		spoopMusicReal.PlayDelayed(spoopMusicRealDelay);
	}

	private void ActivateFinaleMode()
	{
		finaleMode = true;
		entrance_0.Raise();
		entrance_1.Raise();
		entrance_2.Raise();
		entrance_3.Raise();
	}

	public void GetAngry(float value)
	{
		if (!spoopMode)
		{
			ActivateSpoopMode();
		}
		baldiScrpt.GetAngry(value);
	}

	public void ActivateLearningGame()
	{
		learningActive = true;
		UnlockMouse();
		tutorBaldi.Stop();
		if (!spoopMode)
		{
			learnMusic.Play();
		}
	}

	public void DeactivateLearningGame(GameObject subject)
	{
		playerCamera.cullingMask = cullingMask;
		learningActive = false;
		Object.Destroy(subject);
		LockMouse();
		if (player.stamina < 100f)
		{
			player.stamina = 100f;
		}
		if (!spoopMode)
		{
			learnMusic.Stop();
		}
		else if (notebooks == 7 && mode == "story")
		{
			audioDevice.PlayOneShot(aud_AllNotebooks, 0.8f);
		}
	}

	private void IncreaseItemSelection()
	{
		itemSelected = (itemSelected + 1) % 3;
		UpdateItemSelection();
	}

	private void DecreaseItemSelection()
	{
		itemSelected = (itemSelected + 2) % 3;
		UpdateItemSelection();
	}

	private void UpdateItemSelection()
	{
		if ((bool)itemSelect)
		{
			Vector3 vector = slot1Position;
			if (itemSelected == 1)
			{
				vector = slot2Position;
			}
			else if (itemSelected == 2)
			{
				vector = slot3Position;
			}
			itemSelect.anchoredPosition3D = vector + selectorOffset;
		}
		UpdateItemName();
	}

	public void CollectItem(int item_ID)
	{
		int num = itemSelected;
		if (item[0] == 0)
		{
			num = 0;
		}
		else if (item[1] == 0)
		{
			num = 1;
		}
		else if (item[2] == 0)
		{
			num = 2;
		}
		item[num] = item_ID;
		itemSlot[num].texture = itemTextures[item_ID];
		UpdateItemName();
	}

	private bool AimAtItemTarget(out RaycastHit hit)
	{
		return Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out hit);
	}

	private bool InItemRange(RaycastHit hit)
	{
		return Vector3.Distance(playerTransform.position, hit.transform.position) <= 10f;
	}

	private void UseItem()
	{
		RaycastHit hit;
		switch (item[itemSelected])
		{
		case 1:
			player.stamina = player.maxStamina * 2f;
			ResetItem();
			break;
		case 2:
			if (AimAtItemTarget(out hit) && hit.collider.tag == "SwingingDoor" && InItemRange(hit))
			{
				hit.collider.GetComponent<SwingingDoorScript>().LockDoor(15f);
				ResetItem();
			}
			break;
		case 3:
			if (AimAtItemTarget(out hit) && hit.collider.tag == "Door" && InItemRange(hit))
			{
				DoorScript component = hit.collider.GetComponent<DoorScript>();
				if (component.DoorLocked)
				{
					component.UnlockDoor();
					component.OpenDoor();
					ResetItem();
				}
			}
			break;
		case 4:
			if (!NoBsodaFloor.IsPlayerOnBlockedFloor(playerTransform))
			{
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
				ResetItem();
				player.ResetGuilt("drink", 1f);
				audioDevice.PlayOneShot(aud_Soda);
			}
			break;
		case 5:
			if (AimAtItemTarget(out hit) && InItemRange(hit))
			{
				if (hit.collider.name == "BSODAMachine")
				{
					ResetItem();
					CollectItem(4);
				}
				else if (hit.collider.name == "ZestyMachine")
				{
					ResetItem();
					CollectItem(1);
				}
				else if (hit.collider.name == "PayPhone")
				{
					hit.collider.GetComponent<TapePlayerScript>().Play();
					ResetItem();
				}
			}
			break;
		case 6:
			if (AimAtItemTarget(out hit) && hit.collider.name == "TapePlayer" && InItemRange(hit))
			{
				hit.collider.GetComponent<TapePlayerScript>().Play();
				ResetItem();
			}
			break;
		case 7:
			Object.Instantiate(alarmClock, playerTransform.position, cameraTransform.rotation).GetComponent<AlarmClockScript>().baldi = baldiScrpt;
			ResetItem();
			break;
		case 8:
			if (AimAtItemTarget(out hit) && hit.collider.tag == "Door" && InItemRange(hit))
			{
				hit.collider.GetComponent<DoorScript>().SilenceDoor();
				ResetItem();
				audioDevice.PlayOneShot(aud_Spray);
			}
			break;
		case 9:
			if (player.jumpRope)
			{
				player.DeactivateJumpRope();
				playtimeScript.Disappoint();
				ResetItem();
			}
			else if (AimAtItemTarget(out hit) && hit.collider.name == "1st Prize")
			{
				firstPrizeScript.GoCrazy();
				ResetItem();
			}
			break;
		case 10:
			player.ActivateBoots();
			StartCoroutine(BootAnimation());
			ResetItem();
			break;
		case 11:
			StartCoroutine(Teleporter());
			ResetItem();
			break;
		}
	}

	private void SetBootHeight(float y)
	{
		Vector3 localPosition = boots.localPosition;
		localPosition.y = y;
		boots.localPosition = localPosition;
	}

	private IEnumerator BootAnimation()
	{
		float time = 15f;
		float height = 375f;
		boots.gameObject.SetActive(value: true);
		while (height > -375f)
		{
			height -= 375f * Time.deltaTime;
			time -= Time.deltaTime;
			SetBootHeight(height);
			yield return null;
		}
		SetBootHeight(-375f);
		boots.gameObject.SetActive(value: false);
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		boots.gameObject.SetActive(value: true);
		while (height < 375f)
		{
			height += 375f * Time.deltaTime;
			SetBootHeight(height);
			yield return null;
		}
		SetBootHeight(375f);
		boots.gameObject.SetActive(value: false);
	}

	private IEnumerator Teleporter()
	{
		playerCharacter.enabled = false;
		playerCollider.enabled = false;
		int teleports = Random.Range(12, 16);
		int teleportCount = 0;
		float baseTime = 0.2f;
		float currentTime = baseTime;
		while (teleportCount < teleports)
		{
			currentTime -= Time.deltaTime;
			if (currentTime < 0f)
			{
				Teleport();
				teleportCount++;
				baseTime *= 1.1f;
				currentTime = baseTime;
			}
			player.height = (flipped ? 6f : 4f);
			yield return null;
		}
		playerCharacter.enabled = true;
		playerCollider.enabled = true;
	}

	private void Teleport()
	{
		AILocationSelector.GetNewTarget();
		player.transform.position = AILocationSelector.transform.position + Vector3.up * player.height;
		audioDevice.PlayOneShot(aud_Teleport);
	}

	private void ResetItem()
	{
		LoseItem(itemSelected);
	}

	public void LoseItem(int id)
	{
		item[id] = 0;
		itemSlot[id].texture = itemTextures[0];
		UpdateItemName();
	}

	private void UpdateItemName()
	{
		if ((bool)itemText)
		{
			itemText.text = itemNames[item[itemSelected]];
		}
	}

	public void ExitReached()
	{
		exitsReached++;
		if (exitsReached >= 1 && exitsReached <= 3)
		{
			audioDevice.PlayOneShot(aud_Switch, 0.8f);
			spoopMusic.pitch += 0.15f;
		}
	}

	public void DespawnCrafters()
	{
		crafters.SetActive(value: false);
	}

	public void Fliparoo()
	{
		flipped = true;
		player.height = 6f;
		player.fliparoo = 180f;
		player.flipaturn = -1f;
		Camera.main.GetComponent<CameraScript>().offset = new Vector3(0f, -1f, 0f);
	}
}
