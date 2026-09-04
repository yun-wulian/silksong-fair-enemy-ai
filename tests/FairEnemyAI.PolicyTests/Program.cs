using System;
using FairEnemyAI;

internal static class Program
{
    private static int Main()
    {
        try
        {
            AssertTrue(
                FullVisibilityPolicy.IsFullyContained(new ViewportBounds(0.1f, 0.1f, 0.9f, 0.9f), 0.01f),
                "a complete body inside the safe viewport is accepted");
            AssertFalse(
                FullVisibilityPolicy.IsFullyContained(new ViewportBounds(-0.001f, 0.1f, 0.5f, 0.9f), 0f),
                "a partially visible body is rejected even when it intersects the viewport");
            AssertFalse(
                FullVisibilityPolicy.IsFullyContained(new ViewportBounds(0f, 0.1f, 0.9f, 0.9f), 0.01f),
                "the inward margin prevents edge-pixel visibility from authorizing an attack");
            AssertTrue(
                FullVisibilityPolicy.IsFullyContained(new ViewportBounds(0f, 0f, 1f, 1f), 0f),
                "exact full containment is accepted when no inward margin is configured");
            AssertFalse(
                FullVisibilityPolicy.IsFullyContained(new ViewportBounds(0.1f, 0.1f, 0.9f, 0.9f, hasProjection: false), 0f),
                "an invalid projection cannot authorize an attack");

            RetreatDelayState retreat = new();
            AssertTrue(
                RetreatDelayPolicy.ShouldSuppressRetreat(retreat, 24f, 5f, 10f, 0.25f, 1f),
                "entering the too-close range starts the retreat delay");
            AssertTrue(
                RetreatDelayPolicy.ShouldSuppressRetreat(retreat, 16f, 5f, 10.2f, 0.25f, 1f),
                "retreat remains suppressed before the delay expires");
            AssertFalse(
                RetreatDelayPolicy.ShouldSuppressRetreat(retreat, 16f, 5f, 10.25f, 0.25f, 1f),
                "retreat activates when the delay expires");
            AssertFalse(
                RetreatDelayPolicy.ShouldSuppressRetreat(retreat, 30.25f, 5f, 11f, 0.25f, 1f),
                "leaving only the inner threshold does not reset the latched delay");
            AssertFalse(
                RetreatDelayPolicy.ShouldSuppressRetreat(retreat, 16f, 5f, 11.1f, 0.25f, 1f),
                "re-entering before the outer hysteresis boundary grants no second delay");
            AssertFalse(
                RetreatDelayPolicy.ShouldSuppressRetreat(retreat, 36f, 5f, 12f, 0.25f, 1f),
                "reaching the outer hysteresis boundary resets the delay latch");
            AssertTrue(
                RetreatDelayPolicy.ShouldSuppressRetreat(retreat, 25f, 5f, 12.1f, 0.25f, 1f),
                "entering again after reset grants a new delay");

            RetreatDelayState noDelay = new();
            AssertFalse(
                RetreatDelayPolicy.ShouldSuppressRetreat(noDelay, 1f, 5f, 0f, 0f, 1f),
                "a zero configured delay preserves native retreat timing");

            Console.WriteLine("All FairEnemyAI policy tests passed.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static void AssertTrue(bool value, string message)
    {
        if (!value)
        {
            throw new InvalidOperationException("Expected true: " + message);
        }
    }

    private static void AssertFalse(bool value, string message)
    {
        if (value)
        {
            throw new InvalidOperationException("Expected false: " + message);
        }
    }
}
