using UnityEngine;
public class Exerci11 : MonoBehaviour
{
	PhysicsMaterial2D MatSemAtrito;
	SpriteRenderer Espelho;
	string TagObjeto;
	string TagObjetoExit;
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

	void Start()
	{
		MatSemAtrito = new PhysicsMaterial2D ();
		MatSemAtrito.friction = 0f;
		Espelho = GetComponent<SpriteRenderer>();
		TagObjeto = "";
		TagObjetoExit = "";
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
		if (BotaoPular == true && TocaEmColisor== true)
		{
			VelocidadeX = CorpoRigidoPersonagem.velocity.x;
			VelocidadeY = VeloPuloSimples;
			VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
		}
	}
	void OnCollisionStay2D(Collision2D objetotocando)
	{

		TagObjeto = objetotocando.gameObject.tag;
		print (TagObjeto);
		if (TagObjeto == "Gelo") {
			print ("OnCollisionStay2D():" + objetotocando);
			VelocidadeHorizontalMaxima = 20f;
			objetotocando.collider.sharedMaterial = MatSemAtrito;
		}
	}
	void OnCollisionExit2D(Collision2D objetosaindo)
	{
		TagObjetoExit = objetosaindo.gameObject.tag;
		if (TagObjetoExit == "Gelo") {
			print ("OnCollisionExit2D():" + objetosaindo);
			VelocidadeHorizontalMaxima = 9f;
			objetosaindo.collider.sharedMaterial = MatSemAtrito;
		}
	}		
}

