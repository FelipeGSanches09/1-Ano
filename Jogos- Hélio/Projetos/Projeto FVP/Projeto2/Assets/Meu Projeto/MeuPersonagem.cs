using UnityEngine;
using UnityEngine.SceneManagement;

public class MeuPersonagem : MonoBehaviour
{
	//Flip;
	SpriteRenderer Espelho;				//Mudar direção visual do personagem;

	//OnTrigger;
	float TriggerTocado;				//Objeto  tocado Trigger;
	string TagTrigger;					//Tag do Trigger;

	//OnCollider;
	string TagObjeto;					//Tag do Collider;
	float objetoTocado;					//Objeto tocado;
	float objetoTocando;				//Objeto tocando;

	//Pular;
	bool BotaoPular;					//Ver se tocou no "Espaço";
	float VeloPuloSimples;				//Velocidade do pulo;
	bool TocaEmColisor;					//Ver se toca ou não em algum colisor;

	//Andar;
	float VelocidadeHorizontalMaxima;	//Armazena a velocidade horizontal máxima;	
	float DirecaoHorizontal;			//Armazena a direção que o usuário colocou;

	//Andar e Pular;
	Vector2 VetorVelocidadePersonagem;	//Armazena o vetor da velocidade do personagem;	
	float VelocidadeX;					//Armazena a velocidade horizontal do personagem;
	float VelocidadeY;					//Armazena a velocidade vertical ou de pulo do persoangem;

	//Personagem;
	Collider2D ColisorPersonagem;		//Armazena o colisor do personagem; 
	Rigidbody2D CorpoRigidoPersonagem;	//Armazena o corpo rígido do personagem;

	//Objetos;
	Vector2 NovaVelo;					//Armazena o vetor da velocidade do objeto; 
	Rigidbody2D CorpoRigObjToca;		//Armazena o corpo rígido do objeto;

	void Start()	//Programa começa, incia Start;
	{
		//Flip;
		Espelho = GetComponent<SpriteRenderer>();							//Pega o componente para SpriteRender e coloca no Espelho;		

		//Tags;
		TagObjeto = "";														//Não tem nenhuma tag de objeto;
		TagTrigger = "";													//Não tem nenhuma tag Trigger;

		//Pular;
		BotaoPular = false;													//Espaço não foi apertado;
		TocaEmColisor = false;												//Não toca em nehum colisor;
		VeloPuloSimples = 9;												//Velocidade do Pulo é = 9;

		//Andar;
		VelocidadeHorizontalMaxima = 9f;									//Velocidade máxima horizontal é 9;					
		DirecaoHorizontal = 0f;												//Direção horizontal começa é 0;

		//Andar e Pular;
		VelocidadeX = 0f;													//Velocidade horiznotal é 0, PARADO;
		VelocidadeY = 0f;													//Velocidade vertical é 0, PARADO;
		VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);	//Vetor de velocidade (0,0), PARADO;

		//Personagem;
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;			//Velocidade do personagem é o vetor de velocidade;
		CorpoRigidoPersonagem = GetComponent<Rigidbody2D>();				//Pega o CorpoRigido e coloca no Personagem;
		ColisorPersonagem = GetComponent<Collider2D>();						//Pega o Colisor e coloca no Personagem;
		CorpoRigidoPersonagem.gravityScale = 2.0f;							//A escala de gravidade do personagem é 2;
		CorpoRigidoPersonagem.freezeRotation = true;						//O personagem não rotaciona quando batem em colisor;
	} //Fim Start;

	void Update() //Inicia Update, será executado em cada frame;
	{
		//Andar;
		MovimentoHorizontalFlip();	//Movimento horizontal do perosnagem mudando de posição;

		//Pulo;
		PuloUnico(); 				//Personagem pula só uma vez;

	}

	void MovimentoHorizontalFlip()	//Inicia o bloco de Andar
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
		if (BotaoPular == true && TocaEmColisor== true)
		{
			VelocidadeX = CorpoRigidoPersonagem.velocity.x;
			VelocidadeY = VeloPuloSimples;
			VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
		}
	}
	void OnTriggerEnter2D(Collider2D TriggerTocado)
	{

		TagTrigger = TriggerTocado.gameObject.tag;
		if (TagObjeto == "AumentoDeVelocidade")
		{
			print (TagObjeto);
			if (VelocidadeHorizontalMaxima < 10)    
			{
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima + 8f;
				Destroy (TriggerTocado.gameObject);
				print (VelocidadeHorizontalMaxima);
			}
		}


		if (TagObjeto == "DiminuiVelocidade")
		{
			print(VelocidadeHorizontalMaxima);
			if (VelocidadeHorizontalMaxima >= 2)
			{
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima - 4f;
				Destroy (TriggerTocado.gameObject);
			}
		}

		if (TagObjeto == "DiminuiDeSalto") {
			if (VeloPuloSimples > 2) {
				VeloPuloSimples = VeloPuloSimples - 5f;
				print (VeloPuloSimples);
				Destroy (TriggerTocado.gameObject);
			}
		}
		if (TagObjeto == "AumentarSalto")
		{
			if (VeloPuloSimples< 10)
			{
				VeloPuloSimples = VeloPuloSimples + 5f;
				print(VeloPuloSimples);
				Destroy (TriggerTocado.gameObject);

			}
		}
	}	


	void OnCollisionEnter2D (Collision2D objetotocado)
	{
		if (TagObjeto == "Caixa") {
			Rigidbody2D CorpoRigObjToca = objetotocado.rigidbody;
			Vector2 NovaVelo = new Vector2 (5, 5);
			CorpoRigObjToca.velocity = NovaVelo;
			Destroy (objetotocado.gameObject, 2.0f);
		}
		if (TagObjeto == "Finish") {

			SceneManager.LoadScene ("GameOver");
		}
	}
}
