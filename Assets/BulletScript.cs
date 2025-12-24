using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
public EnemyFollowPlayer enemyFollowPlayer;
public float speed;
Rigidbody2D bulletRB;
[SerializeField]public Transform Target;
public void StartGoing()
    {
    bulletRB = GetComponent<Rigidbody2D>();
    Vector2 moveDir = (Target.transform.position - transform.position).normalized * speed;
    bulletRB.velocity = new Vector2 (moveDir.x*speed, 0);
    Destroy(this.gameObject,2);    
    }

}
