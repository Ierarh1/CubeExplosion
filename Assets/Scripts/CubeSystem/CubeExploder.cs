using UnityEngine;

public class CubeExploder : MonoBehaviour
{
    [SerializeField] private float _explosionForce = 10f;
    [SerializeField] private float _explosionRadius = 5f;
    [SerializeField] private float _upwardsModifier = 200f;
    [SerializeField] private float _randomTorque = 80f;

    public void Explode(Vector3 center, Cube[] targets)
    {
        foreach (Cube target in targets)
        {
            if (target.TryGetComponent(out Rigidbody rigidbody) == true) 
            {
                rigidbody.AddExplosionForce(_explosionForce, center, _explosionRadius, _upwardsModifier, ForceMode.Impulse);
                rigidbody.AddTorque(Random.insideUnitSphere * _randomTorque, ForceMode.Impulse);
            }      
        }
    }

    public void AreaExplosion(Vector3 center, float scaleMultiplier)
    {
        float finalRadius = _explosionRadius * scaleMultiplier;
        float finalForce = _explosionForce * scaleMultiplier;

        Collider[] hitColliders = Physics.OverlapSphere(center, finalRadius);

        foreach (Collider hitCollider in hitColliders)
        {
            if (hitCollider.TryGetComponent(out Rigidbody rigidbody) && hitCollider.TryGetComponent(out Cube cube))
            {
                rigidbody.AddExplosionForce(finalForce, center, finalRadius, 1f, ForceMode.Impulse);

                rigidbody.AddTorque(Random.insideUnitSphere * 50f, ForceMode.Impulse);
            }
        }
    }
}
