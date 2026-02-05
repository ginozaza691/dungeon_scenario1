using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class isGrounded : MonoBehaviour
{
    public bool IsGrounded = true;
    [SerializeField]private Transform groundCheck;
    [SerializeField]private LayerMask groundLayer;
    [SerializeField] private float radius;
    void Update()
    {
        IsGroundedCheck();
    }
    public void IsGroundedCheck()
    {
        if (Physics2D.OverlapCircle(groundCheck.position, radius, groundLayer))
        {
            IsGrounded = true;
        }
        else
        {
            IsGrounded = false;
        }
    }
}
