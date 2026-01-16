using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class computa : MonoBehaviour
{
    public GameObject headQuaterPC;
    private bool opened = false;
    private bool playerInRange = false;

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            opened = !opened; // toggle
            headQuaterPC.SetActive(opened);
            Debug.Log("E pressed");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }
    }
