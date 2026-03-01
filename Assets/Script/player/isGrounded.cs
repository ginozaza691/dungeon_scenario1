using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class isGrounded : MonoBehaviour
{
    public bool IsGrounded;
    [SerializeField]private GameObject groundCheck;
    [SerializeField]private LayerMask groundLayer;
    [SerializeField] private float radius;
    void FixedUpdate()
    {
        IsGroundedCheck();
    }
    public void IsGroundedCheck()
    {
        if (Physics2D.OverlapCircle(groundCheck.transform.position, radius, groundLayer) != null)
        {
            IsGrounded = true;
        }
        else
        {
            IsGrounded = false;
        }
    }
    void OnDrawGizmosSelected()
    {
         Gizmos.color = new Color(0.75f, 0.0f, 0.0f, 0.75f);
         Gizmos.DrawSphere(groundCheck.transform.position, radius);
    }
}
