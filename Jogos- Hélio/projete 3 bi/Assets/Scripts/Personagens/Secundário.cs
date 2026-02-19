using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Secundário : MonoBehaviour {

	Transform TransformObj;

	public float velocidadeHorizontalMax = 5f;
	float velocidadeX;
	private float direcaoHorizontal;

	bool TocaEmColisor;
	bool BotaoPular;
	float velocidadeY;
	float velopulo = 5;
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
		BotaoPular = false;
		TocaEmColisor = false;

		ColisorPersonagem = GetComponent<Collider2D>();
		corpo = GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sprite = GetComponent<SpriteRenderer>();
		corpo.gravityScale = 2.0f;
		corpo.freezeRotation = true;
		TransformPerso = GetComponent<Transform> ();
	}

	void Update()
	{
		KnockLogic();
		Ataque();
		pular();
		andar();
		Soltar ();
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
		bool botaoD = Input.GetKey(KeyCode.D);
		bool botaoE = Input.GetKey (KeyCode.A);

		if (botaoD == true) {
			direcaoHorizontal = 1;
			sprite.flipX = false;

		} else if (botaoE == true) {
			direcaoHorizontal = -1;
			sprite.flipX = true;

		} else {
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
		BotaoPular = Input.GetKeyDown(KeyCode.W);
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
		if (Input.GetKey(KeyCode.KeypadEnter))
		{
			anim.SetBool("Ataque", true);
		}
		else if(Input.GetKey(KeyCode.KeypadEnter))
			anim.SetBool("Ataque", false);

	}
	public GameObject attackAreaHeroi2;


	public void EnableAttackCollider()
	{
		attackAreaHeroi2.SetActive(true);
	}

	// Outro evento de animação chama esse depois
	public void DisableAttackCollider()
	{
		attackAreaHeroi2.SetActive(false);
	}

	void OnCollisionEnter2D(Collision2D objTocado){

		string tagTocado = objTocado.gameObject.tag;

		if (tagTocado.Contains("destruir")){

			GameObject dinheiro = objTocado.transform.GetChild(0).gameObject;

			dinheiro.transform.parent = null;

			dinheiro.AddComponent<BoxCollider2D>();

			Destroy(objTocado.gameObject);
		}

	}

	void OnCollisionStay2D(Collision2D objTocando){

		string tag = objTocando.gameObject.tag;

		if (tag.Contains ("mover") == true) {

			bool Tocando = Input.GetKey (KeyCode.RightShift);

			if (Tocando == true) {
				objTocando.transform.parent = TransformPerso;

				TransformObj = objTocando.transform;
			}

		}

	}

	void Soltar ()
	{
		bool soltar = Input.GetKeyUp(KeyCode.RightShift);

		if (soltar == true) {

			if (TransformObj != null) {

				TransformObj.parent = null;

				TransformObj = null;
			}

		}

	}

}