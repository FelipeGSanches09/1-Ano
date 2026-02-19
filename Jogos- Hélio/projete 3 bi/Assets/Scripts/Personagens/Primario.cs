using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using UnityEngine.SceneManagement;

public class Primario : MonoBehaviour
{
	bool BonusVida = false;
	float TempoVida = 10.0f;

    public Text UI;
    float Qtd = 5;

    Transform TransformObj;
    string tagTocado;

    public float velocidadeHorizontalMax = 5f;
    float velocidadeX;
    private float direcaoHorizontal;

    bool TocaEmColisor;
    bool BotaoPular;
    float velocidadeY;
    float velopulo = 14;
    private float direcaoVertical;
    public float velocidadeVerticalMax = 5f;

    private Vector2 vetorVelocidadePersonagem;
    Collider2D ColisorPersonagem;
    private Rigidbody2D corpo;
    private Animator anim;
    private SpriteRenderer sprite;
    Transform TransformPerso;

    public float kBForca;
    public float kBCont;
    public float kBTempo;
    public bool isKnockRight;

    void Start()
    {

		DontDestroyOnLoad (gameObject);
        tagTocado = "";

        BotaoPular = false;
        TocaEmColisor = false;

        ColisorPersonagem = GetComponent<Collider2D>();
        corpo = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        corpo.gravityScale = 2.0f;
        corpo.freezeRotation = true;
        TransformPerso = GetComponent<Transform>();

    }

    void Update()
    {
        KnockLogic();
        Ataque();
        pular();
        andar();
        Soltar();
		Vida ();


		string Txt = Qtd.ToString();

		UI.text = Txt;


		SalvarArquivo("vidas.txt", Qtd);

		Qtd = LerArquivo("vidas.txt");

    }

    void KnockLogic()
    {
        if (kBCont < 0)
        {
            andar();
        }
        else
        {
            if (isKnockRight == true)
            {
                corpo.velocity = new Vector2(-kBForca, kBForca);
            }
            if (isKnockRight == false)
            {
                corpo.velocity = new Vector2(+kBForca, kBForca);
            }
        }
        kBCont -= Time.deltaTime;
    }

    void andar()
    {
        bool botaoD = Input.GetKey(KeyCode.RightArrow);
        bool botaoE = Input.GetKey(KeyCode.LeftArrow);

        if (botaoD == true)
        {
            direcaoHorizontal = 1;
            sprite.flipX = false;
        }
        else if (botaoE == true)
        {
            direcaoHorizontal = -1;
            sprite.flipX = true;
        }
        else
        {
            direcaoHorizontal = 0;
        }
        velocidadeX = velocidadeHorizontalMax * direcaoHorizontal;
        velocidadeY = corpo.velocity.y;

        vetorVelocidadePersonagem = new Vector2(velocidadeX, velocidadeY);
        corpo.velocity = vetorVelocidadePersonagem;
        anim.SetBool("andando", true);

        if (velocidadeX == 0)
        {
            anim.SetBool("andando", false);
        }
    }
    void pular()
    {
        BotaoPular = Input.GetKeyDown(KeyCode.UpArrow);
        TocaEmColisor = ColisorPersonagem.IsTouchingLayers();


        if (BotaoPular && TocaEmColisor)
        {
            velocidadeX = corpo.velocity.x;
            velocidadeY = velopulo;
            vetorVelocidadePersonagem = new Vector2(velocidadeX, velocidadeY);
            corpo.velocity = vetorVelocidadePersonagem;
        }

    }


    private void Ataque()
    {
        if (Input.GetMouseButtonDown(0))
        {
            anim.SetBool("Ataque", true);
        }
        else if (Input.GetMouseButtonUp(0))
            anim.SetBool("Ataque", false);

    }
    public GameObject attackArea;


    public void EnableAttackCollider()
    {
        attackArea.SetActive(true);
    }

    // Outro evento de animação chama esse depois
    public void DisableAttackCollider()
    {
        attackArea.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D objTocado)
    {

        tagTocado = objTocado.gameObject.tag;
        VerInim(objTocado);
		print (tagTocado);

		if (tagTocado == "vida+") {
			BonusVida = true;
			Qtd = Qtd + 1;
					
		}

		if (tagTocado == "fim01") {
		
			SceneManager.LoadScene ("cena 2");
		}
		if (tagTocado == "chave") {
			Destroy (objTocado.gameObject);
		
		}
        if (tagTocado == "ponto")
        {

          
        }

        if (tagTocado.Contains("destruir"))
        {

            GameObject dinheiro = objTocado.transform.GetChild(0).gameObject;

            dinheiro.transform.parent = null;

            dinheiro.AddComponent<BoxCollider2D>();

            Destroy(objTocado.gameObject);
        }

        if (tagTocado.Contains ("armadilha")) {

        	Rigidbody2D corpoArmadilha;

        	corpoArmadilha = GameObject.FindGameObjectWithTag ("pedra").GetComponent<Rigidbody2D> ();

        	corpoArmadilha.gravityScale = 1.5f;

        }
		if (tagTocado.Contains ("pedra")){

			Qtd = Qtd  - 1;
		}

    }

    void OnCollisionStay2D(Collision2D objTocando)
    {

        string tagTocando = objTocando.gameObject.tag;

        if (tagTocando.Contains("mover") == true)
        {

            bool Tocando = Input.GetKey(KeyCode.RightShift);

            if (Tocando == true)
            {
                objTocando.transform.parent = TransformPerso;

                TransformObj = objTocando.transform;
            }

        }

    }

    void Soltar()
    {
        bool soltar = Input.GetKeyUp(KeyCode.RightShift);

        if (soltar == true)
        {

            if (TransformObj != null)
            {

                TransformObj.parent = null;

                TransformObj = null;
            }

        }

    }

    void VerInim(Collision2D objTocado)
    {
        if (tagTocado.Contains("destruirInim01"))
        {
            GameObject objInim = objTocado.gameObject.transform.parent.gameObject;
            Destroy(objInim);
            Destroy(objTocado.gameObject);

        }

    }

    void SalvarArquivo(string nome, float Valor)
    {

        string textoValor = Valor.ToString();

        File.WriteAllText(nome, textoValor);

    }

    float LerArquivo(string nome)
    {

        string conteudo = File.ReadAllText(nome);

		float vidas = float.Parse(conteudo);
        return vidas;

    }

	void Vida (){
		if (BonusVida == true) {

			if (TempoVida >= 0) {
				TempoVida = TempoVida - Time.deltaTime;
			
			} else {
			
				BonusVida = false;
				TempoVida = 10.0f;
				Qtd = Qtd - 1;
			}
		
		}
	
	}

}
