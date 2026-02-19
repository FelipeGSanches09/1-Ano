using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;
public class Fase02 : MonoBehaviour {

	// Use this for initialization
	public Text lblPontos;
	void Start () {
		string nomeAquivo = "pontos.txt";
		string todosPontos = File.ReadAllText(nomeAquivo);



		lblPontos.text = todosPontos;
		print (todosPontos);
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
