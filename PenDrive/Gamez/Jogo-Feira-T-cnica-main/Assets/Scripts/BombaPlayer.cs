using UnityEngine;

public class BombaPlayer : MonoBehaviour
{
	public GameObject bombPrefab; // arraste o prefab da bomba no inspector
	public Transform spawnPoint;  // opcional: posição exata para spawn

    public float Tempo;
    float atual;

	void Update()
	{

        if (atual <= 0) // tecla para soltar bomba
        {
            Vector3 pos = spawnPoint ? spawnPoint.position : transform.position;
            Instantiate(bombPrefab, pos, Quaternion.identity);
            atual = Tempo;
        }
        else
        {
            atual -= Time.deltaTime;

        }

	}
}