namespace MatchZy;

// pracZy: which spawn marker a player is aiming at, for the +use teleport.
// No CounterStrikeSharp types here so it can be unit tested (see tests/).
public static class SpawnAimLogic
{
    public const float MarkerHeight = 100f; // height of the beam drawn by ShowSpawnBeam
    public const float AimRadius = 24f;     // how far off the beam the crosshair may be
    public const float MaxRange = 3000f;

    // eye: the player's eye position; pitch/yaw in degrees (Source: positive pitch looks down).
    // markers: spawn positions (the bottom of each beam). Returns the index of the nearest marker
    // the view ray passes through, or null.
    public static int? FindAimedMarker((float X, float Y, float Z) eye, float pitch, float yaw,
        IReadOnlyList<(float X, float Y, float Z)> markers)
    {
        double p = pitch * Math.PI / 180, y = yaw * Math.PI / 180;
        double dx = Math.Cos(p) * Math.Cos(y), dy = Math.Cos(p) * Math.Sin(y), dz = -Math.Sin(p);
        double flat = dx * dx + dy * dy;
        if (flat < 1e-6) return null; // looking straight up or down

        int? best = null;
        double bestT = double.MaxValue;
        for (int i = 0; i < markers.Count; i++)
        {
            var m = markers[i];
            // Point on the ray closest to the beam's vertical line (in the horizontal plane).
            double t = ((m.X - eye.X) * dx + (m.Y - eye.Y) * dy) / flat;
            if (t <= 0 || t > MaxRange || t >= bestT) continue;

            double offX = eye.X + t * dx - m.X, offY = eye.Y + t * dy - m.Y;
            double z = eye.Z + t * dz;
            if (offX * offX + offY * offY <= AimRadius * AimRadius && z >= m.Z - 10 && z <= m.Z + MarkerHeight + 10)
            {
                best = i;
                bestT = t;
            }
        }
        return best;
    }
}
