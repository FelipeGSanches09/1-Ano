using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Exerci7 : MonoBehaviour
{
	public Text MostraPontosAmarelo;
	public Text MostraPontosVermelho; 
	SpriteRenderer Espelho;
	string TagObjeto;
	float objetoTocado;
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
	int ContaEstrelaAmarela;
	int ContaEstrelaVermelha;
	int VerificaFase;
	int ContaPulo;



	void Start()
	{
		ContaPulo = 0;
		VerificaFase = 0;
		ContaEstrelaAmarela = 0;
		ContaEstrelaVermelha = 0;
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
		MovimentoVerticalOuPuloUnico();

	}

	void MovimentoHorizontalFlip()
	{
		TocaEmColisor = ColisorPersonagem.IsTouchingLayers ();
		if (VerificaFase == 1 || VerificaFase == 2) {
			DirecaoHorizontal = Input.GetAxis ("Horizontal");
			VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
			VelocidadeY = CorpoRigidoPersonagem.velocity.y;
			VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
			if (DirecaoHorizontal < 0) {
				Espelho.flipX = true;
			}
			if (DirecaoHorizontal > 0) {
				Espelho.flipX = false;
			}
		} else if (VerificaFase == 3) {
			print (VerificaFase);
			DirecaoHorizontal = 1;

			VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
			VelocidadeY = CorpoRigidoPersonagem.velocity.y;
			VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
		}

	}

	void MovimentoVerticalOuPuloUnico()
	{
		if (VerificaFase == 1) {
			DirecaoVertical = Input.GetAxis ("Vertical");
			VelocidadeX = CorpoRigidoPersonagem.velocity.x;
			VelocidadeY = VelocidadeMaximaVertical * DirecaoVertical;
			VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
		} else if (VerificaFase == 2) {
			BotaoPular = Input.GetButtonDown ("Jump");
			TocaEmColisor = ColisorPersonagem.IsTouchingLayers ();
			if (BotaoPular == true && ContaPulo <= 2) {
				VelocidadeX = CorpoRigidoPersonagem.velocity.x;
				VelocidadeY = VeloPuloSimples;
				VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY);
				CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
				ContaPulo = ContaPulo + 1;
			}
			if (TocaEmColisor == true) {
				ContaPulo = 0;
			}
		} else if (VerificaFase == 3) {
			BotaoPular = Input.GetButtonDown("Jump");
			if (BotaoPular == true && TocaEmColisor == true) {
				VelocidadeX = CorpoRigidoPersonagem.velocity.x;
				VelocidadeY = VeloPuloSimples;
				VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY);
				CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
			}
		}
	}
	void OnCollisionEnter2D(Collision2D objetotocado)
	{

		TagObjeto = objetotocado.gameObject.tag;
		print (TagObjeto);
		if (TagObjeto == "chao01") {
			VerificaFase = 1;
		}
		if (TagObjeto == "chao02") {
			VerificaFase = 2;
		}
		if (TagObjeto == "chao03") {
			VerificaFase = 3;
		}
		if (TagObjeto == "Finish") {
			SceneManager.LoadScene ("Tela GameOver");
		}
		if (TagObjeto == "EstrelaAmarela") {
			ContaEstrelaAmarela = ContaEstrelaAmarela + 1;
			if (VerificaFase == 3) { 
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima + 8f;
			}
			string textoEstrelaAmarela = ContaEstrelaAmarela.ToString ();
			MostraPontosAmarelo.text = textoEstrelaAmarela;
			Destroy (objetotocado.gameObject);
		}
		if (TagObjeto == "EstrelaVermelha") {
			ContaEstrelaVermelha = ContaEstrelaVermelha + 1;
			if (VerificaFase == 3) {
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima - 4f;
			}
			string textoEstrelaVermelha = ContaEstrelaVermelha.ToString ();
			MostraPontosVermelho.text = textoEstrelaVermelha;
			Destroy (objetotocado.gameObject);
		}
		if (TagObjeto == "Caixa") {
			Rigidbody2D CorpoRigObjToca = objetotocado.rigidbody;
			Vector2 NovaVelo = new Vector2 (5, 5);
			CorpoRigObjToca.velocity = NovaVelo;
			Destroy (objetotocado.gameObject, 2.0f);
		}
		if (TagObjeto == "AumentoDeVelocidade")
		{
			if (VelocidadeHorizontalMaxima < 10)    
			{
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima + 8f;
				Destroy (objetotocado.gameObject);
			}
		}


		if (TagObjeto == "DiminuiVelocidade")
		{
			print(VelocidadeHorizontalMaxima);
			if (VelocidadeHorizontalMaxima >= 2)
			{
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima - 4f;
				Destroy (objetotocado.gameObject);
			}
		}

		if (TagObjeto == "DiminuiDeSalto") {
			if (VeloPuloSimples > 2) {
				VeloPuloSimples = VeloPuloSimples - 5f;
				print (VeloPuloSimples);
				Destroy (objetotocado.gameObject);
			}
		}
		if (TagObjeto == "AumentarSalto")
		{
			if (VeloPuloSimples< 10)
			{
				VeloPuloSimples = VeloPuloSimples + 5f;
				print(VeloPuloSimples);
				Destroy (objetotocado.gameObject);

			}
		}
		if (TagObjeto == "novafase") {
			SceneManager.LoadScene ("fase02");
		}
		if (TagObjeto == "fase03") {
			SceneManager.LoadScene ("fase3");
		}
	}
}
