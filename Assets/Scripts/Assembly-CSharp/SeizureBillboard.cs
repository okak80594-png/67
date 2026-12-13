using UnityEngine;

public class SeizureBillboard : MonoBehaviour
{
	private void LateUpdate()
	{
		Vector3 normalized = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
		base.transform.LookAt(base.transform.position + normalized);
	}
}
