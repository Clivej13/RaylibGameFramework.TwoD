using System.Numerics;

namespace RaylibGameFramework.TwoD;

// Choose a local waypoint around the nearest circular obstacle ahead of a moving object.
public static class CircleSteering
{
    public static Vector2 AroundObstacles(Vector2 position, Vector2 target,
        IReadOnlyList<Vector2> obstacles, float lookAhead, float clearance,
        float forwardOffset, float preferredSide = 1f, float minimumAhead = 0f)
    {
        if (!float.IsFinite(lookAhead) || lookAhead <= 0f)
            throw new ArgumentOutOfRangeException(nameof(lookAhead));
        if (!float.IsFinite(clearance) || clearance <= 0f)
            throw new ArgumentOutOfRangeException(nameof(clearance));
        if (!float.IsFinite(forwardOffset) || forwardOffset < 0f)
            throw new ArgumentOutOfRangeException(nameof(forwardOffset));
        Vector2 route = target - position;
        if (route.LengthSquared() < 0.0001f) return target;
        Vector2 forward = Vector2.Normalize(route);
        Vector2 lateral = new(-forward.Y, forward.X);
        Vector2? nearest = null;
        float nearestForward = float.MaxValue;
        float nearestSide = 0f;
        foreach (Vector2 obstacle in obstacles)
        {
            Vector2 offset = obstacle - position;
            float ahead = Vector2.Dot(offset, forward);
            float side = Vector2.Dot(offset, lateral);
            if (ahead < minimumAhead || ahead >= lookAhead
                || MathF.Abs(side) >= clearance || ahead >= nearestForward)
                continue;
            nearest = obstacle;
            nearestForward = ahead;
            nearestSide = side;
        }
        if (nearest is null) return target;
        float direction = MathF.Abs(nearestSide) > 0.5f
            ? (nearestSide > 0f ? -1f : 1f)
            : MathF.Sign(preferredSide);
        return nearest.Value
            + lateral * direction * clearance
            + forward * forwardOffset;
    }
}
