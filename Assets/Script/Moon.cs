using UnityEngine;

public class Moon : CelestialBody
{
    protected override void InitializeBody()
    {
        // Moons are lighter by default
        mass = 5f;
        gravityStrength = 1f;
    }
}