using UnityEngine;
using UnityEngine.InputSystem;

public class SwordAttack : MonoBehaviour
{
    public Transform puntoAtaque;
    public float rangoAtaque = 1f;
    public LayerMask enemyLayer;

    void Update()
    {
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            Atacar();
        }
    }

    void Atacar()
    {
        Collider2D[] enemigos = Physics2D.OverlapCircleAll(
            puntoAtaque.position, rangoAtaque, enemyLayer
        );

        foreach (Collider2D enemigo in enemigos)
        {
            EnemyController2 ec = enemigo.GetComponent<EnemyController2>();
            if (ec != null)
                ec.RecibirDanio();
        }

       
        
    }

    void OnDrawGizmosSelected()
    {
        if (puntoAtaque != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(puntoAtaque.position, rangoAtaque);
        }
    }
}