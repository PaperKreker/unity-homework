using UnityEngine;

namespace SampleGame.Ai
{
    public static class EntityExtensions
    {
        public static bool IsAlive(this GameObject entity) =>
            entity && (!entity.TryGetComponent(out HealthComponent health) || health.IsAlive);

        public static bool IsEnemyOf(this GameObject entity, TeamComponent team) =>
            entity &&
            entity != team.gameObject &&
            entity.TryGetComponent(out HealthComponent health) && health.IsAlive &&
            team.IsEnemy(entity);
    }
}
