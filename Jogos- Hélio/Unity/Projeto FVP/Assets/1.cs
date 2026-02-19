using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimentoPersonagem : MonoBehaviour {

	float VeloX;
	float VeloY;
	float VeloMaxHor;
	float DirHor;
	Vector2 VetorVelPer;
	Rigidbody2D CorpoRigPer;
	void Start () {
		CorpoRigPer = GetComponent<Rigidbody2D>();
		CorpoRigPer.gravityScale = 1f;
		CorpoRigPer.freezeRotation = true;
		VeloX = 0f;
		VeloY=0f;
		VeloMaxHor = 2.5f;
		DirHor = 0f;
		VetorVelPer = new Vector2 (VeloX, VeloY);
		CorpoRigPer.velocity = VetorVelPer;
	}
	

	void Update () {
		MovimentoHorizontal ();
	}
	void MovimentoHorizontal(){

		DirHor = Input.GetAxis ("Horizontal");
			
		VeloX= VeloMaxHor*DirHor;
		VeloY=CorpoRigPer.velocity.y;
		VetorVelPer= new Vector2 (VeloX,VeloY);
		CorpoRigPer.velocity=VetorVelPer;
	}

}
