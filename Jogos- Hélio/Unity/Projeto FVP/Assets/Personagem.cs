using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Personagem : MonoBehavior {
	// Variáveis para controlar a velocidade do personagem
	float VelocidadeX; // Velocidade no eixo X (horizontal)
	float VelocidadeY; // Velocidade no eixo Y (vertical)
	float VelocidadeHorizontalMaxima; // Velocidade máxima que o personagem pode atingir no eixo X
	float DirecaoHorizontal; // Direção do movimento horizontal (-1 para esquerda, 1 para direita, 0 para parado)
	Vector2 VetorVelocidadePersonagem; // Vetor que armazena a velocidade do personagem em X e Y
	Rigidbody2D CorpoRigidoPersonagem; // Referência ao componente Rigidbody2D do personagem
	void Start () { // Método chamado uma vez no início do jogo
		CorpoRigidoPersonagem = GetComponent<Rigidbody2D> (); // Obtém o componente Rigidbody2D do objeto ao qual este script está anexado
		CorpoRigidoPersonagem.gravityScale = 1f;// Define a escala da gravidade para o Rigidbody2D (1 é o valor padrão)
		CorpoRigidoPersonagem.freezeRotation = true; // Congela a rotação do Rigidbody2D para evitar que o personagem gire ao colidir com algo
		// Inicializa as variáveis de velocidade
		VelocidadeX = 0f; // Começa parado no eixo X
		VelocidadeY = 0f; // Começa parado no eixo Y
		VelocidadeHorizontalMaxima = 2.5f; // Define a velocidade máxima no eixo X
		DirecaoHorizontal = 0f; // Começa sem direção definida
		VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY);// Cria um vetor de velocidade inicial para o personagem
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem; // Aplica o vetor de velocidade ao Rigidbody2D para mover o personagem
	}
	void Update () { // Método chamado uma vez por frame (quadro)
		MovimentoHorizontal (); // Chama o método para controlar o movimento horizontal do personagem
	}
	void MovimentoHorizontal(){ // Método para controlar o movimento horizontal do personagem
		// Obtém a direção horizontal a partir do input do jogador (teclado ou controle)
		// Input.GetAxis("Horizontal") retorna um valor entre -1 e 1:
		// -1 para esquerda, 1 para direita, 0 se nenhuma tecla estiver sendo pressionada
		DirecaoHorizontal = Input.GetAxis ("Horizontal");
		VelocidadeX =VelocidadeHorizontalMaxima * DirecaoHorizontal;// Calcula a velocidade no eixo X multiplicando a direção pela velocidade máxima
		VelocidadeY = CorpoRigidoPersonagem.velocity.y; // Mantém a velocidade atual no eixo Y (para não interferir na gravidade ou pulo)
		VetorVelocidadePersonagem = new Vector2 (VelocidadeX, VelocidadeY); // Cria um novo vetor de velocidade com os valores calculados
		CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem; // Aplica o vetor de velocidade ao Rigidbody2D para mover o personagem
	}
}
