using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFollowPlayer : MonoBehaviour
{
public float speed;
public float maxDistance;
public float minDistance;
public float fireRate;
public float nextFireTime;
public Transform target;
public SpriteRenderer srd;
[SerializeField] public Rigidbody2D rb;
[SerializeField] public RectTransform rectTransform;
public float lineofsite;
public float shootingRange;
public GameObject bullet;
public GameObject bulletParent;
public playerSwich playerSwich;

void Start() 
{
    rb = GetComponent<Rigidbody2D>();
    srd = GetComponent<SpriteRenderer>();
    rb.freezeRotation = true;
}
void Update()
{
    //transform.position = Vector2.MoveTowards(this.transform.position,player.position,speed*Time.deltaTime);
    //rb.velocity = Vector2.MoveTowards(this.transform.position,player.position,speed*Time.deltaTime);
    //float distanceFromPlayer = Vector2.Distance(player.position, transform.position);
    /*if(distanceFromPlayer < lineofsite)
        {
            transform.position = Vector2.MoveTowards(this.transform.position,player.position,speed*Time.deltaTime); 
    }*/
    }
private void FixedUpdate() 
    {
    if(target == playerSwich.Target){
    float dir = target.position.x - rb.position.x;
    float dist = Mathf.Abs(dir);
        if(dist > maxDistance)
        {
            rb.velocity = new Vector2(Mathf.Sign(dir)*speed, rb.velocity.y);
        }
        else if (dist < minDistance)
        {
            rb.velocity = new Vector2(-Mathf.Sign(dir)*speed, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
        srd.flipX = dir > 0;
        if (dist <= shootingRange && nextFireTime < Time.time)
        {
           fire(); 
        }
        }
        else
        {
            target = playerSwich.Target;
        }
    }
private void OnDrawGizmosSelected() 
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position,shootingRange);
        Gizmos.DrawWireSphere(transform.position,maxDistance);
    }
public void fire()
    {
            GameObject _bullet = Instantiate(bullet,bulletParent.transform.position,Quaternion.identity);
            BulletScript __bullet = _bullet.GetComponent<BulletScript>();
            __bullet.Target = target;
            __bullet.StartGoing();
            nextFireTime = Time.time + fireRate; 
    }
}
