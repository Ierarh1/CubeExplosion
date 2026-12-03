using UnityEngine;

public class CubeExploder : MonoBehaviour
{
    [SerializeField] private float _explosionForce = 10f;
    [SerializeField] private float _explosionRadius = 5f;
    [SerializeField] private float _upwardsModifier = 1f;
    [SerializeField] private float _randomTorque = 80f;

    public void Explode(Vector3 center, float scaleMultiplier)
    {
        float radius = _explosionRadius * scaleMultiplier;
        float force = _explosionForce * scaleMultiplier;

        Collider[] hitColliders = Physics.OverlapSphere(center, radius);

        foreach (Collider hitCollider in hitColliders)
        {
            if (hitCollider.TryGetComponent(out Rigidbody rigidbody) && hitCollider.TryGetComponent(out Cube cube))
            {
                rigidbody.AddExplosionForce(force, center, radius, _upwardsModifier, ForceMode.Impulse);

                rigidbody.AddTorque(Random.insideUnitSphere * _randomTorque, ForceMode.Impulse);
            }
        }
    }
}
