using UnityEngine;

public class RaioPlayer : MonoBehaviour
{
	public GameObject lightningPrefab;

    public float Tempo;
    float atual;


	void Update()
	{
        if (atual <= 0) // tecla para chamar o raio
		{
			Instantiate(lightningPrefab, Vector3.zero, Quaternion.identity);
            atual = Tempo;
		}
        else
        {
            atual -= Time.deltaTime;

        }

	}
}
