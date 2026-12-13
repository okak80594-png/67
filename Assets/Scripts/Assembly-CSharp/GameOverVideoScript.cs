using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverVideoScript : MonoBehaviour
{
	private float delay;

	private void Start()
	{
		delay = 4f;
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
