using System.Numerics;
using RaylibGameFramework.TwoD;
using Xunit;

public sealed class TwoDTests
{
    [Fact]
    public void SweptMovementStopsAtObstacle()
    {
        var obstacle = new[] { new Vector2(5f, 0f) };
        Vector2 moved = CircleCollision.Move(
            Vector2.Zero, new Vector2(10f, 0f), obstacle,
            new Vector2(-100f), new Vector2(100f), 1f);
        Assert.True(moved.X < 5f);
        Assert.True(CircleCollision.Clear(moved, obstacle, 1f));
    }

    [Fact]
    public void SteeringFindsWaypoint()
    {
        var obstacle = new[] { new Vector2(5f, 0f) };
        Vector2 waypoint = CircleSteering.AroundObstacles(
            Vector2.Zero, new Vector2(10f, 0f), obstacle,
            lookAhead: 10f, clearance: 2f, forwardOffset: 1f);
        Assert.Equal(2f, MathF.Abs(waypoint.Y));
    }

    [Fact]
    public void SpriteLayoutAndPlaybackAreUsableFromAnotherAssembly()
    {
        var layout = new SpriteSheetLayout(16, 2, 4, 2);
        Assert.Equal(256, layout.ExpectedWidth);
        layout.ValidateImageSize(256, 32);
        var playback = new SpritePlayback(layout, 4f);
        playback.Play(1, loop: false);
        playback.Update(1f);
        Assert.Equal(3, playback.FrameIndex);
        Assert.True(playback.IsComplete);
        playback.Play(0, loop: true);
        playback.Update(1.25f);
        Assert.Equal(1, playback.FrameIndex);
        Assert.False(playback.IsComplete);
    }
}
