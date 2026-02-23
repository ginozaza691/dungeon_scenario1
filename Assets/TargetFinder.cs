using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class TargetFinder : MonoBehaviour
{
    Transform position;
    public GameObject Target;
    public float radius;
    [SerializeField]LayerMask entityLayer;
    AIDestinationSetter aIPath;
        playerAutoplay playerAutoplay;
    private void Start() {
        playerAutoplay = GetComponent<playerAutoplay>();
        radius = playerAutoplay.lineofsite;
        position = GetComponent<Transform>();
        aIPath = GetComponent<AIDestinationSetter>();
    }

       void Update()
    {
Collider2D hit = Physics2D.OverlapCircle(position.position,radius,entityLayer);
if (hit != null && hit.CompareTag("Enemy"))
{
 Target = hit.gameObject;
 aIPath.target = Target.transform;

}
    }
}
