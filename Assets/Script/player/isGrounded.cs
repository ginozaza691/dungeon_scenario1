using System.Collections;
using System.Collections.Generic;
using cherrydev;
using UnityEngine;

public class isGrounded : MonoBehaviour
{
    public bool IsGrounded;
    public bool platform;
    public Collider2D hit;
    [SerializeField]private LayerMask CurrentGround;
    [SerializeField]private GameObject groundCheck;
    [SerializeField]private LayerMask groundLayer;
    [SerializeField] private float radius;
    void FixedUpdate()
    {
        IsGroundedCheck();
    }
    public void IsGroundedCheck()
    {
        hit = Physics2D.OverlapCircle(groundCheck.transform.position, radius, groundLayer);
        if (hit != null)
        {
            IsGrounded = true;
            isPlatform();
        }
        else
        {
            IsGrounded = false;
        }
    }
    public bool isPlatform()
    {
    if(hit != null)
    {
    if(hit.tag == "platform")
        {
            platform = true;
        }
        else
        {
            platform = false;
        }
        }
    return platform;
    }
    void OnDrawGizmosSelected()
    {
         Gizmos.color = new Color(0.75f, 0.0f, 0.0f, 0.75f);
         Gizmos.DrawSphere(groundCheck.transform.position, radius);
    }
}
