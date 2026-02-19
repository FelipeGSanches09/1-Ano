using UnityEngine;

public class SpaceInvadersAudio : MonoBehaviour
{
	public AudioSource SomTiro;
	public AudioSource SomEx;
	public AudioSource Som1;

	public Transform posicaoAreaSom1;

	void Start()
	{

		Som1.loop = true;
		Som1.volume = 0.9f;
		Som1.Play();
	}

	public void TocarTiro()
	{
		AudioSource.PlayClipAtPoint(SomTiro.clip, posicaoAreaSom1.position);
	}

	public void TocarExplosao()
	{
		AudioSource.PlayClipAtPoint(SomEx.clip, posicaoAreaSom1.position);
	}

	public void PararMusica()
	{
		Som1.Stop();
	}
}
