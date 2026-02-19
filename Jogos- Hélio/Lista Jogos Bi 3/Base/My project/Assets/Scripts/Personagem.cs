using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class Personagem : MonoBehaviour
{
	int contachave = 0;

	float tempoMaca = 4.0f;
	float tempoBanana = 2.0f;
	float tempoTomate = 9.0f;
	float tempoCenoura = 5.0f;

	bool bonusMaca = false;
	bool bonusBanana = false;
	bool bonusTomate = false;
	bool bonusCenoura = false;

	bool chave = false;
	public Text UI;
	float Qtd = 0;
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
	int contaPulo=0;
	int maxPulo=1;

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

		SalvarArquivo("vidas.txt", Qtd);
		Qtd = LerArquivo("vidas.txt");
	}

	void Update()
	{
		KnockLogic();
		Ataque();
		pular();
		andar();
		Soltar();
		VerificarBonus ();
	}

	void KnockLogic()
	{

		if (corpo == null)
		{
			corpo = GetComponent<Rigidbody2D>();
			if (corpo == null) return; 
		}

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

		if (BotaoPular && TocaEmColisor && contaPulo < maxPulo) {
			contaPulo += 1; 
			velocidadeX = corpo.velocity.x;
			velocidadeY = velopulo;
			vetorVelocidadePersonagem = new Vector2 (velocidadeX, velocidadeY);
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
		print(tagTocado);

		contaPulo = 0;
		if (tagTocado == "Ponto01")
		{
			Qtd = Qtd + 1;
			Destroy(objTocado.gameObject);
		}
		if (tagTocado == "Ponto02")
		{
			Qtd = Qtd + 2;
			Destroy(objTocado.gameObject);
		}

		if (tagTocado.Contains("portal01"))
		{
			GameObject portal = GameObject.FindGameObjectWithTag("portal02");
			if (portal != null)
			{
				Vector2 posDest = portal.GetComponent<Transform>().position;
				float xDest = posDest.x;
				float yDest = posDest.y;
				xDest = xDest + 1.5f;
				transform.position = new Vector2(xDest, yDest);
			}
		}

		if (tagTocado.Contains("portal02"))
		{
			GameObject portal = GameObject.FindGameObjectWithTag("portal02");
			if (portal != null)
			{
				Vector2 posDest = portal.GetComponent<Transform>().position;
				float xDest = posDest.x;
				float yDest = posDest.y;
				xDest = xDest + 1.5f;
				transform.position = new Vector2(xDest, yDest);
			}
		}
		if (tagTocado.Contains("portal03"))
		{
			GameObject portal = GameObject.FindGameObjectWithTag("portal04");
			if (portal != null)
			{
				Vector2 posDest = portal.GetComponent<Transform>().position;
				float xDest = posDest.x;
				float yDest = posDest.y;
				xDest = xDest + 1.5f;
				transform.position = new Vector2(xDest, yDest);
			}
		}

		if (tagTocado.Contains("portal04"))
		{
			GameObject portal = GameObject.FindGameObjectWithTag("portal03");
			if (portal != null)
			{
				Vector2 posDest = portal.GetComponent<Transform>().position;
				float xDest = posDest.x;
				float yDest = posDest.y;
				xDest = xDest + 1.5f;
				transform.position = new Vector2(xDest, yDest);
			}
		}

		if (tagTocado.Contains("destruir"))
		{
			if (objTocado.transform.childCount > 0)
			{
				GameObject dinheiro = objTocado.transform.GetChild(0).gameObject;
				dinheiro.transform.parent = null;
				dinheiro.AddComponent<BoxCollider2D>();
			}
			Destroy(objTocado.gameObject);
		}

		if (tagTocado.Contains("armadilha"))
		{
			GameObject objMorte = GameObject.FindGameObjectWithTag("morte");
			if (objMorte != null)
			{
				Rigidbody2D corpoArmadilha = objMorte.GetComponent<Rigidbody2D>();
				if (corpoArmadilha != null)
				{
					corpoArmadilha.gravityScale = 1.5f;
				}
			}
			Destroy(objTocado.gameObject);
			Destroy(objMorte.gameObject);
		}

		if (tagTocado.Contains("Chave"))
		{
			chave = true;
			contachave += 1;
			Destroy(objTocado.gameObject);
			if (contachave == 4) {
				GameObject objMorte = GameObject.FindGameObjectWithTag("porta02");
				Destroy(objMorte.gameObject);
			}
		}

		if (tagTocado.Contains("porta") && chave == true)
		{
			SceneManager.LoadScene("Fim");
		}
		if (tagTocado.Contains("maca")){
			velocidadeHorizontalMax += 5;
			bonusMaca = true;
			Destroy(objTocado.gameObject);
		}

		if (tagTocado.Contains("banana")){
			direcaoHorizontal = 1;
			bonusBanana = true;
			Destroy(objTocado.gameObject);
		}

		if (tagTocado.Contains("tomate")){
			maxPulo = 3;
			bonusTomate = true;
			Destroy(objTocado.gameObject);
		}
		if (tagTocado.Contains("cenoura")){
			velopulo += 5;
			bonusCenoura = true;
			Destroy(objTocado.gameObject);
		}

	}

	void OnCollisionStay2D(Collision2D objTocando)
	{

		string tagTocando = objTocando.gameObject.tag;
		print(tagTocando);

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
		if (tagTocado.Contains("destruir01") && Input.GetKeyDown(KeyCode.LeftControl))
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

	void VerificarBonus(){
		if (bonusMaca == true) {
			if (tempoMaca >= 0) {
				tempoMaca -= Time.deltaTime;
			} else {
				bonusMaca = false;
				tempoMaca = 4;
				velocidadeHorizontalMax = 5f;
			}
		}
		if (bonusBanana == true) {
			if (tempoBanana >= 0) {
				tempoBanana -= Time.deltaTime;
				direcaoHorizontal = 1;
				velocidadeX = velocidadeHorizontalMax * direcaoHorizontal;
				velocidadeY = corpo.velocity.y;

				vetorVelocidadePersonagem = new Vector2(velocidadeX, velocidadeY);
				corpo.velocity = vetorVelocidadePersonagem;
				anim.SetBool("andando", true);
			} else {
				bonusBanana = false;
				tempoBanana = 2;
				direcaoHorizontal = 0;
			}
		}
		if (bonusTomate == true) {
			if (tempoTomate >= 0) {
				tempoTomate -= Time.deltaTime;
			} else {
				bonusTomate = false;
				tempoTomate = 3;
				maxPulo = 1;
			}
		}
		if (bonusCenoura == true) {
			if (tempoCenoura >= 0) {
				tempoCenoura -= Time.deltaTime;
			} else {
				bonusCenoura = false;
				tempoCenoura = 5;
				velopulo = 14f;
			}
		}				
	}


}
