using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public abstract class CelestialBody : MonoBehaviour
{
    [Header("Core Settings")]
    public float mass = 1000f;
    public float gravityStrength = 5f;

    [Header("Orbit Target")]
    public CelestialBody orbitTarget;

    [Header("Orbit Mode")]
    public bool useSimpleOrbit = true;
    public float orbitSpeed = 10f;

    [Header("Auto Moon Spawn")]
    public GameObject moonPrefab;
    public int moonCount = 0;
    public float moonOrbitStartDistance = 3f;
    public float moonOrbitSpacing = 0.5f;
    public float moonOrbitSpeedMin = 15f;
    public float moonOrbitSpeedMax = 40f;

    protected List<Rigidbody> moons = new List<Rigidbody>();
    protected Rigidbody rb;

    private Vector3 orbitOffset;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.mass = mass;

        InitializeBody();

        if (orbitTarget != null && useSimpleOrbit)
        {
            orbitOffset = transform.position - orbitTarget.transform.position;
            rb.isKinematic = true;
        }
        else
        {
            rb.isKinematic = false;
        }

        if (moonCount > 0 && moonPrefab != null)
        {
            SpawnMoons();
        }
    }

    protected virtual void Update()
    {
        if (orbitTarget != null && useSimpleOrbit)
        {
            PerformSimpleOrbit();
        }
    }

    protected abstract void InitializeBody();

    private void PerformSimpleOrbit()
    {
        orbitOffset = Quaternion.AngleAxis(
            orbitSpeed * Time.deltaTime,
            Vector3.up
        ) * orbitOffset;

        transform.position = orbitTarget.transform.position + orbitOffset;
    }

    private void SpawnMoons()
    {
        for (int i = 0; i < moonCount; i++)
        {
            float distance = moonOrbitStartDistance + (i * moonOrbitSpacing);

            Vector3 randomDirection = Random.onUnitSphere;
            randomDirection.y = 0f; // Keep moons on same orbital plane
            randomDirection.Normalize();

            Vector3 spawnPosition = transform.position + randomDirection * distance;

            GameObject moonObj = Instantiate(moonPrefab, spawnPosition, Quaternion.identity);

            Moon moonScript = moonObj.GetComponent<Moon>();
            if (moonScript != null)
            {
                moonScript.orbitTarget = this;
                moonScript.useSimpleOrbit = true;
                moonScript.orbitSpeed = Random.Range(moonOrbitSpeedMin, moonOrbitSpeedMax);
            }
        }
    }
}