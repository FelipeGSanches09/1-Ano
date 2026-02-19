using UnityEngine;

public class Personagem : MonoBehaviour
{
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
        DirecaoHorizontal = Input.GetAxis("Horizontal");
        VelocidadeX = VelocidadeHorizontalMaxima * DirecaoHorizontal;
        VelocidadeY = CorpoRigidoPersonagem.velocity.y;
        VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
        CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
        if (DirecaoHorizontal < 0)
        {
            Espelho.flipX = true;
        }
        if (DirecaoHorizontal > 0)
        {
            Espelho.flipX = false;
        }


    }

    void PuloUnico()
    {
        BotaoPular = Input.GetButtonDown("Jump");
        TocaEmColisor = ColisorPersonagem.IsTouchingLayers();
        if (BotaoPular == true && TocaEmColisor == true)
        {
            VelocidadeX = CorpoRigidoPersonagem.velocity.x;
            VelocidadeY = VeloPuloSimples;
            VetorVelocidadePersonagem = new Vector2(VelocidadeX, VelocidadeY);
            CorpoRigidoPersonagem.velocity = VetorVelocidadePersonagem;
        }
    }
    void OnCollisionEnter2D(Collision2D objetotocado)
    {

        TagObjeto = objetotocado.gameObject.tag;
        print(TagObjeto);
        if (TagObjeto == "Caixa")
        {
            Rigidbody2D CorpoRigObjToca = objetotocado.rigidbody;
            Vector2 NovaVelo = new Vector2(5, 5);
            CorpoRigObjToca.velocity = NovaVelo;
            Destroy(objetotocado.gameObject, 2.0f);
        }
        if (TagObjeto == "AumentoDeVelocidade")
        {
            if (VelocidadeHorizontalMaxima < 10)
            {
                VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima + 8f;
                Destroy(objetotocado.gameObject);
            }
        }


        if (TagObjeto == "DiminuiVelocidade")
        {
            print(VelocidadeHorizontalMaxima);
            if (VelocidadeHorizontalMaxima >= 2)
            {
                VelocidadeHorizontalMaxima = VelocidadeHorizontalMaxima - 4f;
                Destroy(objetotocado.gameObject);
            }
        }

        if (TagObjeto == "DiminuiDeSalto")
        {
            if (VeloPuloSimples > 2)
            {
                VeloPuloSimples = VeloPuloSimples - 5f;
                print(VeloPuloSimples);
                Destroy(objetotocado.gameObject);
            }
        }
        if (TagObjeto == "AumentarSalto")
        {
            if (VeloPuloSimples < 10)
            {
                VeloPuloSimples = VeloPuloSimples + 5f;
                print(VeloPuloSimples);
                Destroy(objetotocado.gameObject);

            }
        }
        if (TagObjetoTocado == "Finish")
        {
            SceneManager.LoadScene("TelaDeGameOver");
        }
        else if (TagObjetoTocado == "Fim01")
        {
            SceneManager.LoadScene("Fase02");
        }
        else if (TagObjetoTocado == "Fim02")
        {
            SceneManager.LoadScene("Fase03");
        }
        else if (TagObjetoTocado == "Fim03")
        {
            SceneManager.LoadScene("FaseFinal");
        }

    }
}
