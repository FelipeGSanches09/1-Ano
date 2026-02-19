using JetBrains.Annotations;
using UnityEngine;

public class TriggerDamage : MonoBehaviour
{
    
    public Primario personagem;
    public Secundário Player2;
    private void OnCollisionEnter2D(Collision2D collision)
    {
       
        if (collision.gameObject.tag == "Player" && collision.gameObject.tag == "Player2")
        {


            personagem.kBCont = personagem.kBTempo;
            if (collision.transform.position.x <= transform.position.x)
            {
                personagem.isKnockRight = true;
            }
            if (collision.transform.position.x > transform.position.x)
            {
                personagem.isKnockRight = false;
            }
            

            Animator anim = collision.gameObject.GetComponent<Animator>();
            anim.SetTrigger("TomaDano");
        }
    }
  }
