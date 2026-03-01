using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class TargetFinder : MonoBehaviour
{
    public GameObject Target;
    public float radius;
    [SerializeField]LayerMask entityLayer;
    public Transform gfx;
    playerAutoplay playerAutoplay;
    AIDestinationSetter aIDestinationSetter;

        private void Start() 
    {
        gfx = GetComponent<Transform>();
        playerAutoplay = GetComponent<playerAutoplay>();
        radius = playerAutoplay.lineofsite;
        aIDestinationSetter = GetComponent<AIDestinationSetter>();
        
    }
    void Update()
    {Collider2D hit = Physics2D.OverlapCircle(gfx.position,radius,entityLayer);
if (hit != null && hit.CompareTag("Enemy"))
{
    Target = hit.gameObject;
    aIDestinationSetter.target = Target.transform;
}
else if(hit == null)
{
    Target = null;
    aIDestinationSetter.target = null;
}
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(gfx.position,radius);
    }

}
