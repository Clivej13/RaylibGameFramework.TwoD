using System.Numerics;

namespace RaylibGameFramework.TwoD;

// Swept circular movement against stationary circular footprints at a chosen separation.
public static class CircleCollision
{
    public static Vector2 Move(Vector2 start, Vector2 displacement,
        IReadOnlyList<Vector2> obstacles, Vector2 minimum, Vector2 maximum,
        float separation)
    {
        ValidateSeparation(separation);
        Vector2 target = Vector2.Clamp(start + displacement, minimum, maximum);
        Vector2 contact = FurthestClear(start, target, obstacles, separation);
        if (contact == target) return target;

        // Preserve sideways motion after contact so an object can slide around obstacles.
        Vector2? closest = null;
        float distanceSquared = float.MaxValue;
        foreach (Vector2 obstacle in obstacles)
        {
            float distance = Vector2.DistanceSquared(contact, obstacle);
            if (distance < distanceSquared)
            {
                closest = obstacle;
                distanceSquared = distance;
            }
        }
        if (closest is null) return contact;
        Vector2 normal = contact - closest.Value;
        if (normal.LengthSquared() < 0.000001f) return contact;
        normal = Vector2.Normalize(normal);
        Vector2 remainder = target - contact;
        Vector2 tangent = remainder - Vector2.Dot(remainder, normal) * normal;
        Vector2 slideTarget = Vector2.Clamp(contact + tangent, minimum, maximum);
        return FurthestClear(contact, slideTarget, obstacles, separation);
    }

    private static Vector2 FurthestClear(Vector2 start, Vector2 target,
        IReadOnlyList<Vector2> obstacles, float separation)
    {
        Vector2 travel = target - start;
        float lengthSquared = travel.LengthSquared();
        if (lengthSquared < 0.000001f) return start;
        float firstContact = 1f;
        float separationSquared = separation * separation;
        foreach (Vector2 obstacle in obstacles)
        {
            Vector2 offset = start - obstacle;
            float c = offset.LengthSquared() - separationSquared;
            // Existing penetration can be introduced by placement or a state change.
            // Ignore that obstacle until the objects separate so movement remains possible.
            if (c < -0.0001f) continue;
            float b = 2f * Vector2.Dot(offset, travel);
            float discriminant = b * b - 4f * lengthSquared * c;
            if (discriminant <= 0.000001f) continue;
            float root = MathF.Sqrt(discriminant);
            float entry = (-b - root) / (2f * lengthSquared);
            float exit = (-b + root) / (2f * lengthSquared);
            if (exit <= 0f || entry >= firstContact) continue;
            firstContact = Math.Max(0f, entry);
        }
        if (firstContact >= 1f) return target;
        float margin = 0.0001f / MathF.Sqrt(lengthSquared);
        return Vector2.Lerp(start, target, Math.Max(0f, firstContact - margin));
    }

    public static bool Clear(Vector2 position, IReadOnlyList<Vector2> obstacles,
        float separation)
    {
        ValidateSeparation(separation);
        float separationSquared = separation * separation;
        foreach (Vector2 obstacle in obstacles)
            if (Vector2.DistanceSquared(position, obstacle)
                < separationSquared - 0.0001f)
                return false;
        return true;
    }

    private static void ValidateSeparation(float separation)
    {
        if (!float.IsFinite(separation) || separation <= 0f)
            throw new ArgumentOutOfRangeException(nameof(separation));
    }
}
