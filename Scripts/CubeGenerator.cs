using System.Collections.Generic;
using UnityEngine;

public class CubeGenerator : MonoBehaviour
{
    [SerializeField] private Explosion _explosion;

    private void Start()
    {
        _explosion = gameObject.GetComponent<Explosion>();
    }

    public List<Rigidbody> GenerateCubes(int minCount = 2, int maxCount = 6)
    {
        int cubeCount = Randomizer.GetRandomPositiveNumber(minCount, maxCount);
        List<Rigidbody> explodableObjects = new List<Rigidbody>();

        for (int i = 0; i < cubeCount; i++)
        {
            GameObject cube = Instantiate(gameObject, transform.position, transform.rotation);

            HalveParameters(cube);

            explodableObjects.Add(cube.GetComponent<Rigidbody>());
        }

        return explodableObjects;
    }

    private void HalveParameters(GameObject other)
    {
        Explosion explosion = other.GetComponent<Explosion>();

        if (explosion != null)
        {
            other.transform.localScale = gameObject.transform.localScale / 2;

            explosion.SetExplosionProbability(_explosion.ExplosionProbability / 2);
            explosion.SetExplosionForce(_explosion.ExplosionForce / 2);
            explosion.SetExplosionRadius(_explosion.ExplosionRadius / 2);
        }
    }
}
