using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Porta : MonoBehaviour {
	Animator Animacao;
	string TagObjeto;
	float objetoTocado;
	Collider2D ColisorPersonagem;

	void Start () {
		TagObjeto = "";
		ColisorPersonagem = GetComponent<Collider2D>();
		Animacao = gameObject.GetComponent<Animator> ();
	}

	void Update () {
		
	}
	void OnCollisionEnter2D(Collision2D objetotocado)
	{

		TagObjeto = objetotocado.gameObject.tag;
		print (TagObjeto);
		if (TagObjeto == "Chave") {
			Animacao.SetBool ("abrir", true);
		}
	}
}
