using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class BulletScript : MonoBehaviour
{
public EnemyFollowPlayer enemyFollowPlayer;
public float speed;
public float dmg;
Rigidbody2D bulletRB;
[SerializeField]public Transform Target;
public LayerMask destroyMask;
public HealthManager healthManager;
public void StartGoing()
    {
    healthManager = GameObject.Find("healthManager").GetComponent<HealthManager>();
    bulletRB = GetComponent<Rigidbody2D>();
    Vector2 moveDir = (Target.transform.position - transform.position).normalized * speed;
    bulletRB.velocity = new Vector2 (moveDir.x*speed, 0);
    Destroy(this.gameObject,10);    
    }
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Player")
        {
            healthManager.takingDamage(dmg);
            Destroy(this.gameObject);
        }
        else if(Physics2D.OverlapCircle(this.transform.position,0.2f,destroyMask))
        {
            Destroy(this.gameObject);
        }
    }
}
