using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inimigo01 : MonoBehaviour {

	SpriteRenderer flip;

	Vector2 inicial;
	Vector2 vetor;
	float tempoA;
	float tempoP;
	bool moveD = true;

	float velX = 0f;
	float velY = 0f;
	public float distancia;
	public float velo;
	public Vector2 dire;
	public float veloPulo;

	float direcao;

	Rigidbody2D rb;

	void Start () {
		rb = GetComponent<Rigidbody2D> ();

		rb.freezeRotation = true;

		flip = GetComponent<SpriteRenderer> ();

		inicial = transform.position;

		tempoA = 0f;
		tempoP = 0f;

	}
	

	void Update () {
		mover ();
		pular ();
	}

	void mover (){
		float tempoAnd = tempoA;

		tempoA += Time.deltaTime * velo;

		float movim = Mathf.PingPong (tempoA, distancia);

		if (Mathf.PingPong (tempoAnd,distancia) > Mathf.PingPong (tempoA, distancia)){

			flip.flipX = true;
			direcao = -1;
		}else {
			flip.flipX = false;
			direcao = 1;
		}
		velX = velo * direcao;
		velY = rb.velocity.y;
		vetor = new Vector2 (velX, velY);
		rb.velocity = vetor;

	
	}
	void pular(){
		print (tempoP);
		float tempoPulo = tempoP;
		if (tempoP <= 0) {
			tempoP = 5f;
		}
		if (tempoP >= 5) {
			velY = veloPulo;
		}

		tempoP -= Time.deltaTime;
		velX = rb.velocity.x;
		vetor = new Vector2 (velX,velY);
		rb.velocity = vetor;

	}

}
