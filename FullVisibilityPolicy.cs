namespace FairEnemyAI;

internal readonly struct ViewportBounds
{
    internal ViewportBounds(float minX, float minY, float maxX, float maxY, bool hasProjection = true)
    {
        MinX = minX;
        MinY = minY;
        MaxX = maxX;
        MaxY = maxY;
        HasProjection = hasProjection;
    }

    internal float MinX { get; }

    internal float MinY { get; }

    internal float MaxX { get; }

    internal float MaxY { get; }

    internal bool HasProjection { get; }
}

internal static class FullVisibilityPolicy
{
    internal static bool IsFullyContained(ViewportBounds bounds, float inset)
    {
        if (!bounds.HasProjection || inset < 0f || inset >= 0.5f)
        {
            return false;
        }

        float upper = 1f - inset;
        return bounds.MinX >= inset &&
               bounds.MinY >= inset &&
               bounds.MaxX <= upper &&
               bounds.MaxY <= upper;
    }
}
