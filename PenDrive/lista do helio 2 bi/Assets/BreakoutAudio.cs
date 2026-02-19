using UnityEngine;

public class BreakoutAudio : MonoBehaviour
{
	public AudioSource SomToque;
	public AudioSource SomBloco;
	public AudioSource SomSuspense01;
	public Transform AreaSom1;

	void Start()
	{
		SomSuspense01.loop = true;
		SomSuspense01.volume = 0.9f;
		SomSuspense01.Play();
	}

	void OnCollisionEnter2D(Collision2D col)
	{
		if (col.gameObject.CompareTag("player"))
		{
			AudioSource.PlayClipAtPoint(SomToque.clip, AreaSom1.position);
		}
		else if (col.gameObject.CompareTag("blocos"))
		{
			AudioSource.PlayClipAtPoint(SomBloco.clip, AreaSom1.position);
		}
	}
}
