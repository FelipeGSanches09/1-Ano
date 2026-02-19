using UnityEngine;

public class CaixaBonus : MonoBehaviour
{
	public GameObject[] bonusPrefabs;

	void OnCollisionEnter2D(Collision2D col)
	{
		if (col.gameObject.CompareTag("Player"))
		{
			if (bonusPrefabs != null && bonusPrefabs.Length > 0)
			{
				int r = Random.Range(0, bonusPrefabs.Length);
				Instantiate(bonusPrefabs[r], transform.position, Quaternion.identity);
			}
			else
			{
				Debug.LogWarning("Array bonusPrefabs está vazio ou não foi atribuído!");
			}

			Destroy(gameObject);
		}
	}
}
