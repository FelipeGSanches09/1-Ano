using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plataforma : MonoBehaviour {

	Transform TransformPlat;
	Vector2 Inicial;
	float Tempo;

	public float Distancia;
	public float Velo;
	public Vector2 Dire;


	void Start () {

		TransformPlat = GetComponent<Transform> ();

		Inicial = TransformPlat.position;

		Tempo = 0f;


	}

	void Update () {
		mover ();
	}

	void mover(){

		Tempo += Time.deltaTime * Velo;

		float movim = Mathf.PingPong (Tempo, Distancia);

		transform.position = Inicial + Dire.normalized * movim;
	}

	void OnCollisionEnter2D (Collision2D objTocado){

		string tag = objTocado.gameObject.tag;

		if (tag.Contains ("Player")) {

			objTocado.transform.parent = TransformPlat;

		}

	}

	void OnCollisionExit2D (Collision2D objParou){

		string tagParou = objParou.gameObject.tag;

		if (tagParou.Contains ("Player")) {

			objParou.transform.parent = null;

		}

	}
}
