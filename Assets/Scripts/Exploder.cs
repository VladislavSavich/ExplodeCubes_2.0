using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    private float _minimumDistance = 0.01f;
    private float _powerMultiplier = 10000f;

    public void Explode(Cube cube)
    {
        Collider[] hits = Physics.OverlapSphere(cube.Position, cube.ExplosionRadius);

        foreach (Rigidbody explodableObject in GetExplodableObjects(hits))
        {
            float distance = (explodableObject.transform.position - cube.Position).sqrMagnitude;

            if (distance == 0f)
                distance = _minimumDistance;

            float explosionForce = (cube.ExplosionForce * _powerMultiplier) / distance;
            explodableObject.AddExplosionForce(explosionForce, transform.position, cube.ExplosionRadius);
        }
    }

    public void Explode(Cube cube, List<Rigidbody> rigidbodies)
    {
        foreach (Rigidbody explodableObject in rigidbodies) 
        {
            float distance = (explodableObject.transform.position - cube.Position).sqrMagnitude;

            if (distance == 0f)
                distance = _minimumDistance;

            float explosionForce = cube.ExplosionForce / distance;
            explodableObject.AddExplosionForce(explosionForce, transform.position, cube.ExplosionRadius);
        }
    }

    private List<Rigidbody> GetExplodableObjects(Collider[] hits)
    {
        List<Rigidbody> explodableObjects = new List<Rigidbody>();

        foreach (Collider hit in hits)
            if (hit.attachedRigidbody != null)
                explodableObjects.Add(hit.attachedRigidbody);

        return explodableObjects;
    }
}
