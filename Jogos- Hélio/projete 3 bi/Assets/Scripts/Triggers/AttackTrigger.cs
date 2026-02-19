using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Inimigo01 enemy = other.GetComponent<Inimigo01>();
        if (enemy != null)
        {
            enemy.TakeDamage(1);
        }
    }
}