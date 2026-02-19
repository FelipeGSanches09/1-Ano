using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Sobrevivente : MonoBehaviour
{
	float VelX, VelY;
	public Text UITextPontos, UIVida;
	string TagObjetoTocado;
	int QtdPontos = 0, QtdVida = 3;
	float VelocidadeHorizontalMaxima = 9f, VelocidadePulo = 9f;
	Animator animacao;
	SpriteRenderer spriteRenderer;
	Rigidbody2D corpo;
	Collider2D colisor;
	bool tocandoChao;
	PhysicsMaterial2D materialSemAtrito;
	bool botaoPular;
	Vector2 VetorVelocidadePersonagem;
	public LayerMask layerChao;

	void Start()
	{
		animacao = GetComponent<Animator>();
		spriteRenderer = GetComponent<SpriteRenderer>();
		corpo = GetComponent<Rigidbody2D>();
		colisor = GetComponent<Collider2D>();
		materialSemAtrito = new PhysicsMaterial2D { friction = 0f };
		corpo.gravityScale = 2.0f;
		corpo.freezeRotation = true;
	}

	void Update()
	{
		MovimentoHorizontal();
		Pulo();
	}

	void MovimentoHorizontal()
	{
		float direcao = Input.GetAxis("Horizontal");

		if (direcao != 0)
		{
			corpo.velocity = new Vector2(direcao * VelocidadeHorizontalMaxima, corpo.velocity.y);
			animacao.SetBool("andando", true);
			spriteRenderer.flipX = direcao < 0;
		}
		else
		{
			animacao.SetBool("andando", false);
		}
	}

	void Pulo()
	{
		botaoPular = Input.GetKeyDown(KeyCode.Space);
		tocandoChao = Physics2D.OverlapCircle(transform.position + Vector3.down * 0.1f, 0.2f, layerChao);

		if (botaoPular && tocandoChao)
		{
			VelY = VelocidadePulo;
			VelX = corpo.velocity.x;
			VetorVelocidadePersonagem = new Vector2(VelX, VelY);
			corpo.velocity = VetorVelocidadePersonagem;
			animacao.SetBool("pulando", true);
		}
		else
		{
			animacao.SetBool("pulando", false);
		}
	}

	void OnCollisionEnter2D(Collision2D colisao)
	{
		TagObjetoTocado = colisao.gameObject.tag;

		if (TagObjetoTocado.Contains("N_Atrito"))
			colisao.collider.sharedMaterial = materialSemAtrito;

		if (TagObjetoTocado == "GameOver") SceneManager.LoadScene("TelaDeGameOver");
		else if (TagObjetoTocado == "Fim01") SceneManager.LoadScene("Fase02");
		else if (TagObjetoTocado == "Fim02") SceneManager.LoadScene("Fase03");
		else if (TagObjetoTocado == "Fim03") SceneManager.LoadScene("FaseFinal");
		else if (TagObjetoTocado.Contains("Dano"))
		{
			QtdVida -= 1;
			UIVida.text = QtdVida.ToString();
			Destroy(colisao.gameObject);
		}
		else if (TagObjetoTocado == "velo+")
		{
			if (VelocidadeHorizontalMaxima < 10)
				VelocidadeHorizontalMaxima += 1;
			Destroy(colisao.gameObject);
		}
		else if (TagObjetoTocado == "velo-")
		{
			if (VelocidadeHorizontalMaxima > 2)
				VelocidadeHorizontalMaxima -= 1;
			Destroy(colisao.gameObject);
		}
		else if (TagObjetoTocado == "dica")
		{
			QtdPontos -= 1;
			UITextPontos.text = QtdPontos.ToString();
			Destroy(colisao.gameObject);
		}
	}
}
