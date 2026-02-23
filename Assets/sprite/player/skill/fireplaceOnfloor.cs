using UnityEngine;

public class fireplaceOnfloor : MonoBehaviour
{
    public Transform piwpiwShootingPoint;
    public GameObject bulletPrefab;

    public float spawnDistance = 0.6f; 
    public float Yoffset;

    float lastX;
    float movedDistance;

    void Start()
    {
        lastX = transform.position.x;
        Yoffset = bulletPrefab.GetComponent<skillEffect>().Yoffset;
    }

    void Update()
    {
        float currentX = transform.position.x;

        float delta = Mathf.Abs(currentX - lastX);
        movedDistance += delta;

        if (movedDistance >= spawnDistance)
        {
            UseSkill();
            movedDistance = 0f;
        }

        lastX = currentX;
    }

    void UseSkill()
    {
        Vector3 spawnPos = new Vector3(
            piwpiwShootingPoint.position.x,
            piwpiwShootingPoint.position.y + Yoffset,
            piwpiwShootingPoint.position.z
        );

        Instantiate(bulletPrefab, spawnPos, transform.rotation);
    }
}