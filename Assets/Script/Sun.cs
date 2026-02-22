public class Sun : CelestialBody
{
    protected override void InitializeBody()
    {
        mass = 50000f;
        gravityStrength = 20f;
        orbitTarget = null;
    }
}