using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercicico5 : MonoBehaviour {
	SpriteRenderer Espelho;
	string TagObjeto;
	float objetoTocado;
	float objetoTocando;
	bool BotaoPular;
	float VeloPuloSimples;
	Collider2D ColisorPersonagem;
	bool TocaEmColisor;
	float VelocidadeX;
	float VelocidadeY;
	float VelocidadeHorizontalMaxima;
	float DirecaoHorizontal;
	float VelocidadeMaximaVertical;
	float DirecaoVertical;
	Vector2 VetorVelocidadePersonagem;
	Vector2 NovaVelo;
	Rigidbody2D CorpoRigObjToca;
	Rigidbody2D CorpoRigidoPersonagem;
	int ContaPulo;
	int MaxPulo;

	void Start()
	{
		MaxPulo = 1;
		ContaPulo = 0;
		Espelho = GetComponent<SpriteRenderer>();
		TagObjeto = "";
		BotaoPular = false;
		TocaEmColisor = false;
		VeloPuloSimples = 9;
		CorpoRigidoPersonagem = GetComponent<Rigidbody2D>();
		ColisorPersonagem = GetComponent<Collider2D>();
		CorpoRigidoPersonagem.gravityScale = 2.0f;
		CorpoRigidoPersonagem.freezeRotation = true;
		VelocidadeX = 0f;
		VelocidadeY = 0f;
		VelocidadeHorizontalMaxima = 9f;
		DirecaoHorizontal = 0f;
		VelocidadeMaximaVertical = 2.5f;
		DirecaoVertical = 0f;
		VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;

	}

	void Update()
	{
		MovimentoHorizontalFlip();
		PuloUnico();

	}

	void MovimentoHorizontalFlip()
	{
		DirecaoHorizontal = Input.GetAxis("Horizontal");
		VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
		VelocidadeY = CorpoRigidoPersonagem.velocity.y;
		VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
		if (DirecaoHorizontal<0)
		{
			Espelho.flipX = true;
		}
		if (DirecaoHorizontal>0)
		{
			Espelho.flipX = false;
		}


	}

	void PuloUnico()
	{
		BotaoPular = Input.GetButtonDown("Jump");
		TocaEmColisor = ColisorPersonagem.IsTouchingLayers();
		if (BotaoPular == true && ContaPulo < MaxPulo)
		{
			VelocidadeX = CorpoRigidoPersonagem.velocity.x;
			VelocidadeY = VeloPuloSimples;
			VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
			ContaPulo = ContaPulo + 1;
		}
		if (TocaEmColisor == true) {
			ContaPulo = 0;
		}
	}
	void OnCollisionEnter2D(Collision2D objetotocado)
	{
		TagObjeto = objetotocado.gameObject.tag;
		print (TagObjeto);
		if (TagObjeto == "PuloDuplo") 
		{
			Destroy (objetotocado.gameObject);
			MaxPulo = 2;
		}


		if (TagObjeto.Contains ("Maçã")) 
		{
			Destroy (objetotocado.gameObject);
			MaxPulo = 3;

		}
	}
}

