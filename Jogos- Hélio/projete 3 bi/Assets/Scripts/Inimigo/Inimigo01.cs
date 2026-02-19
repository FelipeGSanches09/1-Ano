using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inimigo01 : MonoBehaviour
{
    bool PegouChave01;
    SpriteRenderer Flip;
    Vector2 Inicial;
    public int vida = 3;
    public bool morto = false;
    private bool takingDamage = false;
    public float tempoInvulneravel = 0.3f;
    private float timerDano = 0f;

    float Tempo;
    bool moveD = true;

    public float Distancia;
    public float Velo;
    public Vector2 Dire;
    public Rigidbody2D corpoRigido;

    void Start()
    {
        PegouChave01 = false;

        if (corpoRigido == null)
        {
            corpoRigido = GetComponent<Rigidbody2D>();
        }
        {

            Flip = GetComponent<SpriteRenderer>();


            Inicial = transform.position;

            Tempo = 0f;


        }
    }
    void Update()
    {
        mover();
        TakeDamageCoroutine(1);
    }

    void mover()
    {
        float tempoAnt = Tempo;

        Tempo += Time.deltaTime * Velo;

        float movim = Mathf.PingPong(Tempo, Distancia);

        if (Mathf.PingPong(tempoAnt, Distancia) > Mathf.PingPong(Tempo, Distancia))
        {

            Flip.flipX = true;
        }
        else
        {
            Flip.flipX = false;
        }

        transform.position = Inicial + Dire.normalized * movim;
    }
    // inimigo tomar dano
    public void TakeDamage(int damage)
    {
        if (!morto && !takingDamage)
        {
            StartCoroutine(TakeDamageCoroutine(damage));
        }
    }

    private IEnumerator TakeDamageCoroutine(int damage)
    {
        takingDamage = true;
        vida -= damage;

        Debug.Log("Inimigo levou dano. Vida atual: " + vida);

        if (vida > 0)
        {

            yield return new WaitForSeconds(0.3f);
            takingDamage = false; // <- ESSA LINHA É ESSENCIAL!
        }
        else
        {
            morto = true;
            Debug.Log("Inimigo morreu. Executando animação de morte.");
            Destroy(gameObject, 1.5f);
        }
            if (corpoRigido != null)
            {
                corpoRigido.bodyType = RigidbodyType2D.Kinematic;
                corpoRigido.gravityScale = 0f;
            }
        
    }
}



	