using UnityEngine;

public class NotebookScript : MonoBehaviour
{
	public float openingDistance;

	public GameControllerScript gc;

	public float respawnTime;

	public bool up;

	public Transform player;

	public GameObject learningGame;

	public AudioSource audioDevice;

	private Vector3 originalPosition;

	private void Start()
	{
		originalPosition = base.transform.position;
		up = true;
	}

	private void Update()
	{
		if (!up && gc.notebooks >= 16 && gc.notebooks <= 272 && gc.notebooks % 16 == 0)
		{
			base.transform.position = new Vector3(base.transform.position.x, originalPosition.y, base.transform.position.z);
			up = true;
		}
		if (gc.mode == "endless")
		{
			if (respawnTime > 0f)
			{
				if ((base.transform.position - player.position).magnitude > 60f)
				{
					respawnTime -= Time.deltaTime;
				}
			}
			else if (!up)
			{
				base.transform.position = new Vector3(base.transform.position.x, 4f, base.transform.position.z);
				up = true;
				audioDevice.Play();
			}
		}
		if (ControlFreak2.CF2Input.GetButtonDown("Fire1") && Time.timeScale != 0f && Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo) && ((hitInfo.transform.tag == "Notebook") & (Vector3.Distance(player.position, base.transform.position) < openingDistance)))
		{
			base.transform.position = new Vector3(base.transform.position.x, -20f, base.transform.position.z);
			up = false;
			respawnTime = 120f;
			gc.CollectNotebook();
			if (gc.notebooks == 3)
			{
				gc.ActivateSpoopMode();
			}
			if (gc.player.stamina <= 100f)
			{
				gc.player.stamina = 100f;
			}
			_ = gc.spoopMode;
		}
	}
}
