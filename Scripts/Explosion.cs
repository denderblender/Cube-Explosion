using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private float _explosionProbability = 1.0f;
    [SerializeField] private float _explosionForce = 5.0f;
    [SerializeField] private float _explosionRadius = 1.0f;

    private List<Rigidbody> _explodableObjects;
    private CubeGenerator _cubeGenerator;

    public float ExplosionProbability => _explosionProbability;
    public float ExplosionForce => _explosionForce;
    public float ExplosionRadius => _explosionRadius;

    private void Start()
    {
        _cubeGenerator = gameObject.GetComponent<CubeGenerator>();
    }

    public void SetExplosionProbability(float explodeProbability)
    {
        if (0.0f <= explodeProbability && explodeProbability <= 1.0f)
        {
            _explosionProbability = explodeProbability;
        }
    }

    public void SetExplosionForce(float explosionForce)
    {
        if (0.0f <= explosionForce)
        {
            _explosionForce = explosionForce;
        }
    }

    public void SetExplosionRadius(float explosionRadius)
    {
        if (0.0f <= explosionRadius)
        {
            _explosionRadius = explosionRadius;
        }
    }

    private void OnMouseUpAsButton()
    {
        TryExplode();   
    }

    public void TryExplode()
    {
        if (Randomizer.GetProbability() <= ExplosionProbability)
        {
            Explode();
        }

        Destroy(gameObject);
    }

    private void Explode()
    {
        foreach (Rigidbody rigidbody in _cubeGenerator.GenerateCubes())
        {
            rigidbody.AddExplosionForce(ExplosionForce, transform.position, ExplosionRadius);
        }
    }
}