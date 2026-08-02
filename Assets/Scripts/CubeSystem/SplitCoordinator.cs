using UnityEngine;

public class SplitCoordinator : MonoBehaviour
{
    [SerializeField] private CubeSpawner _spawner;
    [SerializeField] private CubeDestroyer _destroyer;
    [SerializeField] private CubeExploder _exploder;
    [SerializeField] private float _chanceDivider = 2f;

    private Cube[] children;

    private void OnEnable() =>
        _destroyer.CubeClicked += OnCubeClicked;
    private void OnDisable() =>
        _destroyer.CubeClicked -= OnCubeClicked;

    private void OnCubeClicked(Cube cube)
    {
        Vector3 cubePosition = cube.transform.position;

        float currentScale = cube.transform.localScale.x;

        float explosionMultiplier = Mathf.Max(1f / currentScale);

        if (Random.value >= cube.SplitChance)
        {
            _exploder.AreaExplosion(cubePosition, explosionMultiplier);
        }
        else
        {
            float childrenChance = cube.SplitChance / _chanceDivider;

            children = _spawner.SpawnChildren(cube, childrenChance);

            _exploder.Explode(cubePosition, children);
        }
    }
}
