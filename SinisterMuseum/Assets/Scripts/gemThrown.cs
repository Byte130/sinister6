using UnityEngine;
using System.Collections;

public class gemThrown : MonoBehaviour
{
    private Rigidbody rb;
    private Collider gemCollider;
    private float sphereRadius = 1f;
    [SerializeField] private float GemInAirMultiplier = 3f;
    private bool isInAir = false;
    private bool canPickUpGem = false;

    private Vector3 ColliderCenter => gemCollider != null ? gemCollider.bounds.center : transform.position;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        gemCollider = GetComponent<Collider>();
        StartCoroutine(EnablePickup());
        FollowTargets followTargets = Camera.main.GetComponent<FollowTargets>();
        followTargets.AddTarget(transform);
    }

    private IEnumerator EnablePickup()
    {
        yield return new WaitForSeconds(1f);
        canPickUpGem = true;
    }

    void Update()
    {
        if (!canPickUpGem)
            return;

        isInAir = true;
        Collider[] colliders = Physics.OverlapSphere(ColliderCenter, sphereRadius);

        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag("Ground"))
            {
                isInAir = false;
                break;
            }
        }

        float detectionRadius = isInAir ? sphereRadius * GemInAirMultiplier : sphereRadius;
        Collider[] detectionColliders = Physics.OverlapSphere(ColliderCenter, detectionRadius);

        foreach (Collider collider in detectionColliders)
        {
            if (collider.CompareTag("Player"))
            {
                PlayerMovement playerMovement = collider.GetComponent<PlayerMovement>();
                if (playerMovement != null)
                {
                    playerMovement.hasGem = true;
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(ColliderCenter, sphereRadius);

        if (isInAir)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(ColliderCenter, sphereRadius * GemInAirMultiplier);
        }
    }
}
