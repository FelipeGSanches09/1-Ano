using UnityEngine;

public class Sobrevivente : MonoBehaviour
{
    SpriteRenderer Espelho;
	Animator Animacao;
    float objetoTocado;
    bool BotaoPular;
	bool BotaoAtaque;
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

    void Start()
    {

        Espelho = GetComponent<SpriteRenderer>();
		Animacao = gameObject.GetComponent<Animator> ();
        BotaoPular = false;
		BotaoAtaque = false;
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

    void Update()
    {
        MovimentoHorizontalFlip();
        PuloUnico();
		Ataque (); 

    }

    void MovimentoHorizontalFlip()
    {
        DirecaoHorizontal = Input.GetAxis("Horizontal");
		if (DirecaoHorizontal != 0) {
			VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
			VelocidadeY = CorpoRigidoPersonagem.velocity.y;
			VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
			Animacao.SetBool ("andando", true);
		} else {
			Animacao.SetBool ("andando", false);
		}	
        if (DirecaoHorizontal < 0)
        {
            Espelho.flipX = true;
        }
        if (DirecaoHorizontal > 0)
        {
            Espelho.flipX = false;
        }


    }

    void PuloUnico()
    {
        BotaoPular = Input.GetButtonDown("Jump");
        TocaEmColisor = ColisorPersonagem.IsTouchingLayers();
        if (BotaoPular == true && TocaEmColisor == true)
        {
			Animacao.SetBool ("pulando", true);
			Animacao.SetBool ("andando", false);
            VelocidadeX = CorpoRigidoPersonagem.velocity.x;
            VelocidadeY = VeloPuloSimples;
            VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
            CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
        }
    }
	void Ataque()
	{
		BotaoAtaque = Input.GetKeyDown (KeyCode.Return);
		if (BotaoAtaque == true) {
			Animacao.SetBool ("ataque", true);
		} else {
			Animacao.SetBool ("ataque", false);
		}
	}
	void OnCollisionEnter2D(Collision2D objetoTocado) {
		Animacao.SetBool ("pulando", false);
		Animacao.SetBool ("andando", true);
	}
} 
   


