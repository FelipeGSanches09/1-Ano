
using UnityEngine;

public class Inimigo : MonoBehaviour
{
    float DireHori;
    float VeloHoriMax;
    float VeloX;
    float VeloY;
    Rigidbody2D CorpoRigidoPersonagem;
    void Start()
    {
        VeloHoriMax = 5;
        VeloX = 0;
        DireHori = 1;
        CorpoRigidoPersonagem = GetComponent<Rigidbody2D>();

    }


    void Update()
    {
        MovimentoHorizontalInimigo();

    }


    void MovimentoHorizontalInimigo()
    {
        VeloX = CorpoRigidoPersonagem.velocity.x;
        VeloY = 0;
        if (Vx == 0)
        {
            VeloX = VeloHoriMax * DireHori
            Vector2 Vetor = new Vector2(VeloX, VeloY);
            CorpoRigidoPersonagem.velocity = Vetor;
            DireHori = DireHori * -1;
        }
    }
}
