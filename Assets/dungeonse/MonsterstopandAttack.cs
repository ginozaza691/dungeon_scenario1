using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterstopandAttack : MonoBehaviour
{
[SerializeField] PlayerMovement playerMovement;
[SerializeField] Rigidbody2D rb;
public void closeMovement()
    {
        playerMovement.enabled = false;
        rb.linearVelocity = Vector3.zero;
    }
public void openMovement()
    {
        playerMovement.enabled = true;
    }
}
