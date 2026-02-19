
using UnityEngine;

public class Inimigo : MonoBehaviour {

	Rigidbody2D CorpoRigidoInimigo;
	float VelX;
	float VelY;
	float VelAndar;
	float DireHor;
	void Start () {
		CorpoRigidoInimigo = GetComponent<Rigidbody2D> ();
		CorpoRigidoInimigo.freezeRotation = true;
		VelX = 5;
		VelAndar = 5;
		DireHor = 1;
	}


	void Update () {
		MovimentoHorizontal ();
	}
	void MovimentoHorizontal(){
		VelX = CorpoRigidoInimigo.velocity.x;
		VelY = 0;
		if (VelX == 0) {
			VelX = VelAndar * DireHor;
			Vector2 movimento = new Vector2 (VelX, VelY);
			CorpoRigidoInimigo.velocity = movimento;
			DireHor = 0;

		}
	}
}
