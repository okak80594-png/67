using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonVideoScript : MonoBehaviour
{
	private float delay;

	private void Start()
	{
		delay = 23f;
	}

	private void Update()
	{
		delay -= Time.deltaTime;
		if (delay <= 0f)
		{
			SceneManager.LoadScene("MainMenu");
		}
	}
}
