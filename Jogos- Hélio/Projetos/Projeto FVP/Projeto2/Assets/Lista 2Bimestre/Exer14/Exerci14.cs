using UnityEngine;


public class Exerci14 : MonoBehaviour {
	int ContaPulo;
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
	Vector2 VetorVelocidadePersonagem;
	Vector2 NovaVelo;
	Rigidbody2D CorpoRigObjToca;
	Rigidbody2D CorpoRigidoPersonagem;

	void Start () {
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

		VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
	}

	void Update () {
		MovimentoHorizontalFlip();
		PuloTriplo();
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

	void PuloTriplo()
	{
		BotaoPular = Input.GetButtonDown("Jump");
		TocaEmColisor = ColisorPersonagem.IsTouchingLayers();
		if (BotaoPular == true && ContaPulo <= 3)
		{
			VelocidadeX = CorpoRigidoPersonagem.velocity.x;
			VelocidadeY = VeloPuloSimples;
			VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
			ContaPulo = ContaPulo + 1;
			if (ContaPulo == 1) {
				VeloPuloSimples = VeloPuloSimples*1;
			}
			if (ContaPulo == 2) {
				VeloPuloSimples = VeloPuloSimples * 0.5f;
			}
			if (ContaPulo == 3) {
				VeloPuloSimples = VeloPuloSimples * 0.2f;
			}
		}
		if (TocaEmColisor == true) 
		{
			ContaPulo = 0;
			VeloPuloSimples = 9f;
		}
	}

	void OnTriggerEnter2D(Collider2D objetoTriggerEnter)
	{

	

		TagObjeto = objetoTriggerEnter.gameObject.tag;

		if (TagObjeto == "Caixa") {
			//Rigidbody2D CorpoRigObjToca = objetotocado.rigidbody;
			Vector2 NovaVelo = new Vector2 (5, 5);
			CorpoRigObjToca.velocity = NovaVelo;
			Destroy (objetoTriggerEnter.gameObject, 2.0f);
		}
		if (TagObjeto == "AumentoDeVelocidade")
		{
			if (VelocidadeHorizontalMaxima < 10)    
			{
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima + 8f;
				Destroy (objetoTriggerEnter.gameObject);
			}
		}


		if (TagObjeto == "DiminuiVelocidade")
		{
			print(VelocidadeHorizontalMaxima);
			if (VelocidadeHorizontalMaxima >= 2)
			{
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima - 4f;
				Destroy (objetoTriggerEnter.gameObject);
			}
		}

		if (TagObjeto == "DiminuiDeSalto") {
			if (VeloPuloSimples > 2) {
				VeloPuloSimples = VeloPuloSimples - 5f;
				print (VeloPuloSimples);
				Destroy (objetoTriggerEnter.gameObject);
			}
		}
		if (TagObjeto == "AumentarSalto")
		{
			if (VeloPuloSimples< 10)
			{
				VeloPuloSimples = VeloPuloSimples + 5f;
				print(VeloPuloSimples);
				Destroy (objetoTriggerEnter.gameObject);

			}
		}

	}

}

