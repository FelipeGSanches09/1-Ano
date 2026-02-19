using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Personagem : MonoBehaviour
{
	private float direcaoHorizontal;
	private float direcaoVertical;
	private Vector2 vetorVelocidadePersonagem;

	private Rigidbody2D corpo;
	private Animator anim;
	private SpriteRenderer sprite;

	public float velocidadeHorizontalMax = 5f;
	public float velocidadeVerticalMax = 5f;

	void Start()
	{
		corpo = GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sprite = GetComponent<SpriteRenderer>();

		corpo.gravityScale = 0f;
		corpo.freezeRotation = true;
	}

	void Update()
	{
		MovimentoHorizontal();
		MovimentoVertical();
	}

	void MovimentoHorizontal()
	{
		direcaoHorizontal = Input.GetAxis ("Horizontal");
		if (direcaoHorizontal != 0) {

			float velocidadeX = velocidadeHorizontalMax * direcaoHorizontal;
			float velocidadeY = corpo.velocity.y;

			vetorVelocidadePersonagem = new Vector2 (velocidadeX, velocidadeY);
			corpo.velocity = vetorVelocidadePersonagem;

			anim.SetBool ("andando", true);
			Flip (direcaoHorizontal);
		}
		else 
			anim.SetBool ("andando", false);
	}

	void MovimentoVertical()
	{
		direcaoVertical = Input.GetAxis("Vertical");
		float velocidadeX = corpo.velocity.x;
		float velocidadeY = velocidadeVerticalMax * direcaoVertical;

		vetorVelocidadePersonagem = new Vector2(velocidadeX, velocidadeY);
		corpo.velocity = vetorVelocidadePersonagem;
	}

	void Flip(float horizontal)
	{
		if (horizontal > 0)
			sprite.flipX = false;
		else if (horizontal < 0)
			sprite.flipX = true;
	}
}