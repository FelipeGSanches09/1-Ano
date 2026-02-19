using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Sobrevivente : MonoBehaviour
{
	bool Chave01;
	public Text UITextPontos;
	int QtdPontos;
	int VidaZumbi;
	bool BotaoAtaque;
    public Text UIVida;
    int QtdVida;
    PhysicsMaterial2D MatSemAtri;
    Animator Animacao;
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

    void Start()
    {
		Chave01 = false;
		QtdPontos = 0;
		MatSemAtri = new PhysicsMaterial2D ();
		MatSemAtri.friction = 0f;
        QtdVida = 1;
        Animacao = gameObject.GetComponent<Animator>();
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
        if (DirecaoHorizontal != 0)
        {
            VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
            VelocidadeY = CorpoRigidoPersonagem.velocity.y;
            VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
            CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
			Animacao.SetBool ("andando", true);
        }
        else
        {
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
    void OnCollisionEnter2D(Collision2D objetotocado)
	{
		Animacao.SetBool ("pulando", false);
		Animacao.SetBool ("andando", true);  

		TagObjeto = objetotocado.gameObject.tag;
		print (TagObjeto);
		if (TagObjeto == "Chave01") {
			Chave01 = true;
			Destroy (objetotocado.gameObject);
		}
		if (TagObjeto.Contains ("N_Atrito")) {
			objetotocado.collider.sharedMaterial = MatSemAtri;
		}
			
		if (TagObjeto == "Carro" && Chave01 == true) {
			SceneManager.LoadScene ("Fase03");
		}
	
		if (TagObjeto.Contains ("espinho")) {
			QtdVida = QtdVida - 1;
			string TextoVida = QtdVida.ToString ();
			UIVida.text = TextoVida;
			if (QtdVida == 0) {
				SceneManager.LoadScene ("gamerrr");
			}
		}
		if (TagObjeto == "velo+") {
			if (VelocidadeHorizontalMaxima < 10) {
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima + 1;
			}
			Destroy (objetotocado.gameObject);
		}
		if (TagObjeto == "velo-") {
			if (VelocidadeHorizontalMaxima >= 2) {
				VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima - 1;
			}
			Destroy (objetotocado.gameObject);
		}
		if (TagObjeto.Contains ("ponto")) {
			QtdPontos = QtdPontos + 1;
			string textoPontos = QtdPontos.ToString ();
			UITextPontos.text = textoPontos;
			Destroy (objetotocado.gameObject);
		}
	}
}

