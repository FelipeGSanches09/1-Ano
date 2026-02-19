using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Sobrevivente : MonoBehaviour
{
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
		VidaZumbi = 1;
		MatSemAtri = new PhysicsMaterial2D ();
		MatSemAtri.friction = 0f;
        QtdVida = 3;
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
		Ataque ();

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
            Animacao.SetBool("andando", true);
        }
        else
        {
            Animacao.SetBool("andando", false);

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
            Animacao.SetBool("pulando", true);
            Animacao.SetBool("andando", false);
            VelocidadeX = CorpoRigidoPersonagem.velocity.x;
            VelocidadeY = VeloPuloSimples;
            VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
            CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
        }
    }
	void Ataque()
	{
		BotaoAtaque = Input.GetKeyDown(KeyCode.Return);
		print (BotaoAtaque);
	}
    void OnCollisionEnter2D(Collision2D objetotocado)
    {
        Animacao.SetBool("pulando", false);
        Animacao.SetBool("andando", true);
        TagObjeto = objetotocado.gameObject.tag;
		if (TagObjeto.Contains ("N_Atrito"))
			{
            objetotocado.collider.sharedMaterial = MatSemAtri;
        }

        if (TagObjeto == "GameOver")
        {
            SceneManager.LoadScene("TelaDeGameOver");
        }
        if (TagObjeto == "Fim01")
        {
            SceneManager.LoadScene("Fase02");
        }
        if (TagObjeto == "Fim02")
        {
            SceneManager.LoadScene("Fase03");
        }
        if (TagObjeto == "Fim03")
        {
            SceneManager.LoadScene("FaseFinal");
        }
		if (TagObjeto.Contains ("Dano")){
            QtdVida = QtdVida-1;
            string TextoVida= QtdVida.ToString();
            UIVida.text = TextoVida;
        }
		if (TagObjeto.Contains ("zumbi") && BotaoAtaque == true ) {
			VidaZumbi = VidaZumbi - 1;
			if (VidaZumbi == 0) {
				Destroy (objetotocado.gameObject);
			}
		}
    }
}

