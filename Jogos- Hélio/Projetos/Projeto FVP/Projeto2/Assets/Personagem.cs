using UnityEngine;

public class Personagem : MonoBehaviour {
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

	void Start () {
		TagObjeto = "";
		BotaoPular = false;
		TocaEmColisor = false;
		VeloPuloSimples = 10;
		CorpoRigidoPersonagem = GetComponent<Rigidbody2D>();
		ColisorPersonagem = GetComponent<Collider2D> ();
		CorpoRigidoPersonagem.gravityScale = 2.0f;
		CorpoRigidoPersonagem.freezeRotation = true;
		VelocidadeX = 0f;
		VelocidadeY = 0f;
		VelocidadeHorizontalMaxima = 9f;
		DirecaoHorizontal = 0f;
		VelocidadeMaximaVertical = 2.5f;
		DirecaoVertical=0f;
		VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
	}

	void Update () {
		MovimentoHorizontal();
		PuloUnico ();

	}

	void MovimentoHorizontal() {
		DirecaoHorizontal = Input.GetAxis("Horizontal");
		VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
		VelocidadeY = CorpoRigidoPersonagem.velocity.y;
		VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
	}

	void PuloUnico(){
		BotaoPular = Input.GetButtonDown ("Jump");
		TocaEmColisor = ColisorPersonagem.IsTouchingLayers ();
		if (BotaoPular == true && TocaEmColisor==true) {
			VelocidadeX = CorpoRigidoPersonagem.velocity.x;
			VelocidadeY = VeloPuloSimples;
			VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY);
			CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
		}
	}
	void OnCollisionEnter2D(Collision2D objetotocado){
		TagObjeto = objetotocado.gameObject.tag;
		if (TagObjeto == "AumentoDeVelocidade") {
			if (VelocidadeHorizontalMaxima < 10) {
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima + 4f;

			} 
			else if (TagObjeto == "VelocidadeMenor") {
				if (VelocidadeHorizontalMaxima >= 2) {
					VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima - 9f;

				}
				else if (TagObjeto == "AumentoDeSalto") {
					if (VelocidadeMaximaVertical < 2.4) {
						VelocidadeMaximaVertical = VelocidadeMaximaVertical + 200f;

					}
				}
			}
		}
	}
}




		





