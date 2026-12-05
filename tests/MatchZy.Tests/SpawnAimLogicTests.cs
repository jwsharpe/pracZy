using MatchZy;

namespace MatchZy.Tests;

public class SpawnAimLogicTests
{
    private static readonly (float, float, float) Eye = (0, 0, 64);

    [Fact]
    public void HitsMarkerStraightAhead()
        => Assert.Equal(0, SpawnAimLogic.FindAimedMarker(Eye, 0, 0, new[] { (500f, 0f, 0f) }));

    [Fact]
    public void MissesMarkerOffToTheSide()
        => Assert.Null(SpawnAimLogic.FindAimedMarker(Eye, 0, 0, new[] { (500f, 200f, 0f) }));

    [Fact]
    public void IgnoresMarkerBehindThePlayer()
        => Assert.Null(SpawnAimLogic.FindAimedMarker(Eye, 0, 0, new[] { (-500f, 0f, 0f) }));

    [Fact]
    public void AimingOverTheTopOfTheBeamMisses()
        // 1000 units away, aiming ~10 degrees up passes ~240 units high, well above the 100-unit beam.
        => Assert.Null(SpawnAimLogic.FindAimedMarker(Eye, -10, 0, new[] { (1000f, 0f, 0f) }));

    [Fact]
    public void LookingDownAtNearbyMarkerHits()
        // 200 units ahead, the ray at ~17.7 degrees down reaches z≈0 at the beam's foot.
        => Assert.Equal(0, SpawnAimLogic.FindAimedMarker(Eye, 17.7f, 0, new[] { (200f, 0f, 0f) }));

    [Fact]
    public void PicksTheNearestOfMarkersInLine()
        => Assert.Equal(1, SpawnAimLogic.FindAimedMarker(Eye, 0, 90, new[] { (0f, 900f, 0f), (0f, 300f, 0f) }));

    [Fact]
    public void BeyondMaxRangeMisses()
        => Assert.Null(SpawnAimLogic.FindAimedMarker(Eye, 0, 0, new[] { (SpawnAimLogic.MaxRange + 100, 0f, 0f) }));
}
