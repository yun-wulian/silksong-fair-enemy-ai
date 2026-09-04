namespace FairEnemyAI;

internal sealed class RetreatDelayState
{
    internal bool IsLatched { get; set; }

    internal float RetreatAllowedAt { get; set; }
}

internal static class RetreatDelayPolicy
{
    internal static bool ShouldSuppressRetreat(
        RetreatDelayState state,
        float squaredDistance,
        float retreatDistance,
        float now,
        float activationDelay,
        float resetHysteresis)
    {
        if (retreatDistance < 0f)
        {
            state.IsLatched = false;
            return false;
        }

        float retreatDistanceSquared = retreatDistance * retreatDistance;
        if (squaredDistance <= retreatDistanceSquared)
        {
            if (!state.IsLatched)
            {
                state.IsLatched = true;
                state.RetreatAllowedAt = now + activationDelay;
            }

            return activationDelay > 0f && now < state.RetreatAllowedAt;
        }

        float resetDistance = retreatDistance + resetHysteresis;
        if (state.IsLatched && squaredDistance >= resetDistance * resetDistance)
        {
            state.IsLatched = false;
        }

        return false;
    }
}
