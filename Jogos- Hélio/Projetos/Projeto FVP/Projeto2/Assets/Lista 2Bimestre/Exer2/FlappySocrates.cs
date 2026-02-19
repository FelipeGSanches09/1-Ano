using UnityEngine;
using UnityEngine.SceneManagement;
public class FlappySocrates : MonoBehaviour {

	float objetoTocado;
	float PersonagemTocado;
	string TagObjeto;
	string TagPersonagem;
	SpriteRenderer Espelho;		
	bool BotaoPular;
    bool Descer;
	float VeloPuloSimples;
	Collider2D ColisorPersonagem;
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

	void Start () {

		Espelho = GetComponent<SpriteRenderer> ();
		BotaoPular = false;
        VeloPuloSimples = 10;
		CorpoRigidoPersonagem = GetComponent<Rigidbody2D>();
		ColisorPersonagem = GetComponent<Collider2D>();
		CorpoRigidoPersonagem.gravityScale = 10f;
		CorpoRigidoPersonagem.freezeRotation = true;
		VelocidadeX = 0f;
		VelocidadeY = 0f;
		VelocidadeHorizontalMaxima = 0.5f;
		DirecaoHorizontal = 0f;
		VelocidadeMaximaVertical = 2.5f;
		DirecaoVertical = 0f;
		VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;

	}
	

	void Update () {
		
		MovimentoHorizontalSolo();
		Pulo ();
	}

	void MovimentoHorizontalSolo()
	{
		DirecaoHorizontal = 18;

		VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
		VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
	}
	void Pulo()
	{
		BotaoPular = Input.GetButtonDown("Jump");
        Descer = Input.GetButtonUp("Jump");
		if (BotaoPular == true) {
			VelocidadeX = CorpoRigidoPersonagem.velocity.x;
			VelocidadeY = VeloPuloSimples;
			VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
		}
        if (Descer == true)
        {
            VelocidadeY = -0.5f;
            VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
            CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
        }
	}
		

	void OnCollisionEnter2D(Collision2D objetoTocado)
	{
		TagObjeto = objetoTocado.gameObject.tag;


		if (TagObjeto == "Cano") 
		{
            SceneManager.LoadScene("Tela GameOver");
		}
        if (TagObjeto == "Finish") 
        {
            SceneManager.LoadScene("Fim");
        }


	}
}
