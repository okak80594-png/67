using UnityEngine;

public class StaminaRegenWhileWalking : MonoBehaviour
{
	private PlayerScript ps;

	private CharacterController cc;

	private float walkThreshold;

	private void Start()
	{
		ps = GetComponent<PlayerScript>();
		cc = GetComponent<CharacterController>();
		if (ps != null)
		{
			walkThreshold = ps.walkSpeed * 1.1f;
		}
		else
		{
			walkThreshold = 8f;
		}
	}

	private void Update()
	{
		if (!(ps == null) && !(cc == null) && cc.velocity.magnitude > 0.1f && cc.velocity.magnitude < walkThreshold && ps.stamina < ps.maxStamina)
		{
			ps.stamina += ps.staminaRate * Time.deltaTime;
			if (ps.stamina > ps.maxStamina)
			{
				ps.stamina = ps.maxStamina;
			}
		}
	}
}
