using UnityEngine;
using UnityEngine.SceneManagement;


public class Personagem01 : MonoBehaviour
{
    bool BotaoAndarD;
    bool BotaoAndarE;
    SpriteRenderer Espelho;
    string TagObjeto;
    float objetoTocado;
    bool BotaoPular;
    float VeloPuloSimples;
    Collider2D ColisorPersonagem;
    bool TocaEmColisor;
    float VelocidadeX;
    float VelocidadeY;
    float VelocidadeHorizontalMaxima;
    float DirecaoHorizontal;
    float VelocidadeMaximaVertical;
    float DirecaoVertical;
    Vector2 VetorVelocidadePersonagem;
    Vector2 NovaVelo;
    Rigidbody2D CorpoRigObjToca;
    Rigidbody2D CorpoRigidoPersonagem;

    void Start()
    {
        BotaoAndarD = false;
        BotaoAndarE = false;
        Espelho = GetComponent<SpriteRenderer>();
        TagObjeto = "";
        BotaoPular = false;
        TocaEmColisor = false;
        VeloPuloSimples = 9;
        CorpoRigidoPersonagem = GetComponent<Rigidbody2D>();
        ColisorPersonagem = GetComponent<Collider2D>();
        CorpoRigidoPersonagem.gravityScale = 2.0f;
        CorpoRigidoPersonagem.freezeRotation = true;
        VelocidadeX = 0f;
        VelocidadeY = 0f;
        VelocidadeHorizontalMaxima = 9f;
        DirecaoHorizontal = 0f;
        VelocidadeMaximaVertical = 2.5f;
        DirecaoVertical = 0f;
        VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
        CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;

    }

    void Update()
    {
        MovimentoHorizontalFlip();
        PuloUnico();

    }

    void MovimentoHorizontalFlip()
    {

        BotaoAndarD = Input.GetKey(KeyCode.RightArrow);
        BotaoAndarE = Input.GetKey(KeyCode.LeftArrow);
        if (BotaoAndarD == true)
        {
            DirecaoHorizontal = 1;
            Espelho.flipX = false;
            print(DirecaoHorizontal);

        }
        else if (BotaoAndarE == true)
        {
            DirecaoHorizontal = -1;
            Espelho.flipX = true;
        }
        else
        {
            DirecaoHorizontal = 0;
        }
        print(DirecaoHorizontal);
        VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
        VelocidadeY = CorpoRigidoPersonagem.velocity.y;
        VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
        CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;

    }

    void PuloUnico()
    {
        BotaoPular = Input.GetKeyDown(KeyCode.UpArrow);
        TocaEmColisor = ColisorPersonagem.IsTouchingLayers();
        if (BotaoPular == true && TocaEmColisor == true)
        {
            VelocidadeX = CorpoRigidoPersonagem.velocity.x;
            VelocidadeY = VeloPuloSimples;
            VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
            CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
        }
    }
}
