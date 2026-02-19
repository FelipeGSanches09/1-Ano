using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BauDificil : MonoBehaviour {


	int qtdChave;
	string tagTocado;
	private Animator anim;

	void Start () {

		anim = GetComponent<Animator>();
		qtdChave = 0;
		tagTocado = "";
	}


	void OnCollisionEnter2D (Collision2D objTocado){
		tagTocado = objTocado.gameObject.tag;

		if (tagTocado.Contains ("chave")) {
			qtdChave = qtdChave + 1;
		}

		if (qtdChave == 2 && tagTocado == "abrirBau") {
			anim.SetBool ("abrindo", true);
		}
	}
}
