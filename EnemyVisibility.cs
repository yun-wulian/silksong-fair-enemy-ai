using HutongGames.PlayMaker;
using UnityEngine;

namespace FairEnemyAI;

internal static class EnemyVisibility
{
    internal static bool TryGetEnemy(FsmStateAction action, out HealthManager enemy)
    {
        return TryGetEnemy(action.Owner, out enemy);
    }

    internal static bool TryGetEnemy(GameObject? source, out HealthManager enemy)
    {
        enemy = null!;
        if (source == null)
        {
            return false;
        }

        HealthManager candidate = source.GetComponentInParent<HealthManager>();
        if (candidate == null || candidate.isDead)
        {
            return false;
        }

        enemy = candidate;
        return true;
    }

    internal static bool IsCompleteBodyInsideCamera(HealthManager enemy)
    {
        GameCameras cameras = GameCameras.SilentInstance;
        Camera camera = cameras != null ? cameras.mainCamera : null!;
        if (camera == null || !camera.isActiveAndEnabled)
        {
            return true;
        }

        if (!TryGetPrimaryBodyBounds(enemy, out Bounds bounds) &&
            !TryGetBodyBounds(enemy, requireEnemyLayer: true, out bounds) &&
            !TryGetBodyBounds(enemy, requireEnemyLayer: false, out bounds) &&
            !TryGetPrimaryColliderBounds(enemy, out bounds))
        {
            return true;
        }

        if (!TryProjectBounds(camera, bounds, out ViewportBounds viewportBounds))
        {
            return true;
        }

        return FullVisibilityPolicy.IsFullyContained(viewportBounds, Plugin.ViewportInset.Value);
    }

    private static bool TryGetPrimaryColliderBounds(HealthManager enemy, out Bounds bounds)
    {
        Collider2D collider = enemy.GetComponent<Collider2D>();
        if (collider != null && collider.enabled && collider.gameObject.activeInHierarchy)
        {
            Bounds candidate = collider.bounds;
            if (candidate.size.x > Mathf.Epsilon && candidate.size.y > Mathf.Epsilon)
            {
                bounds = candidate;
                return true;
            }
        }

        bounds = default;
        return false;
    }

    private static bool TryGetPrimaryBodyBounds(HealthManager enemy, out Bounds bounds)
    {
        Renderer renderer = enemy.GetComponent<Renderer>();
        if (renderer != null &&
            IsBodyRenderer(renderer, enemy, enemy.gameObject.layer, requireEnemyLayer: false) &&
            renderer.bounds.size.x > Mathf.Epsilon &&
            renderer.bounds.size.y > Mathf.Epsilon)
        {
            bounds = renderer.bounds;
            return true;
        }

        bounds = default;
        return false;
    }

    private static bool TryGetBodyBounds(HealthManager enemy, bool requireEnemyLayer, out Bounds combined)
    {
        combined = default;
        bool hasBounds = false;
        int enemyLayer = enemy.gameObject.layer;
        Renderer[] renderers = enemy.GetComponentsInChildren<Renderer>(includeInactive: false);

        foreach (Renderer renderer in renderers)
        {
            if (!IsBodyRenderer(renderer, enemy, enemyLayer, requireEnemyLayer))
            {
                continue;
            }

            Bounds candidate = renderer.bounds;
            if (candidate.size.x <= Mathf.Epsilon || candidate.size.y <= Mathf.Epsilon)
            {
                continue;
            }

            if (!hasBounds)
            {
                combined = candidate;
                hasBounds = true;
            }
            else
            {
                combined.Encapsulate(candidate);
            }
        }

        return hasBounds;
    }

    private static bool IsBodyRenderer(Renderer renderer, HealthManager enemy, int enemyLayer, bool requireEnemyLayer)
    {
        if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy)
        {
            return false;
        }

        if (renderer is ParticleSystemRenderer || renderer is TrailRenderer || renderer is LineRenderer)
        {
            return false;
        }

        if (requireEnemyLayer && renderer.gameObject.layer != enemyLayer)
        {
            return false;
        }

        HealthManager nearestOwner = renderer.GetComponentInParent<HealthManager>();
        return nearestOwner == enemy;
    }

    private static bool TryProjectBounds(Camera camera, Bounds bounds, out ViewportBounds result)
    {
        Vector3 min = bounds.min;
        Vector3 max = bounds.max;
        float minX = float.PositiveInfinity;
        float minY = float.PositiveInfinity;
        float maxX = float.NegativeInfinity;
        float maxY = float.NegativeInfinity;

        for (int x = 0; x < 2; x++)
        {
            for (int y = 0; y < 2; y++)
            {
                for (int z = 0; z < 2; z++)
                {
                    Vector3 world = new(
                        x == 0 ? min.x : max.x,
                        y == 0 ? min.y : max.y,
                        z == 0 ? min.z : max.z);
                    Vector3 viewport = camera.WorldToViewportPoint(world);
                    if (viewport.z <= 0f || !IsFinite(viewport.x) || !IsFinite(viewport.y))
                    {
                        result = default;
                        return false;
                    }

                    minX = Mathf.Min(minX, viewport.x);
                    minY = Mathf.Min(minY, viewport.y);
                    maxX = Mathf.Max(maxX, viewport.x);
                    maxY = Mathf.Max(maxY, viewport.y);
                }
            }
        }

        result = new ViewportBounds(minX, minY, maxX, maxY);
        return true;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
