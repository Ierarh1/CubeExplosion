using UnityEngine;

public class SplitCoordinator : MonoBehaviour
{
    [SerializeField] private CubeSpawner _spawner;
    [SerializeField] private CubeExploder _exploder;
    [SerializeField] private float _chanceDivider = 2f;

    private void OnEnable() =>
        _spawner.CubeClicked += OnCubeClicked;
    private void OnDisable() =>
        _spawner.CubeClicked -= OnCubeClicked;

    private void OnCubeClicked(Cube cube)
    {
        Vector3 cubePosition = cube.transform.position;

        float currentScale = cube.transform.localScale.x;

        float explosionMultiplier = Mathf.Max(1f / currentScale);

        if (Random.value < cube.SplitChance)
        {
            float childrenChance = cube.SplitChance / _chanceDivider;

            _spawner.SpawnChildren(cube, childrenChance);
        }

        _exploder.Explode(cubePosition, explosionMultiplier);
    }
}
