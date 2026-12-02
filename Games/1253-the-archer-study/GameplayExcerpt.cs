// The Archer · 房间式弓箭地牢 · WeaponBehavior.Shoot
// 并列箭沿角色侧向展开，让一组箭围绕初始发射点居中。
protected virtual void Shoot(Transform target, Vector3 spawnPosition, Vector3 direction, int arrowsCount, float spacing, float damage)
{
    var player = StageController.Player;

    var left = Quaternion.Euler(0, -90, 0) * direction.NormalizeXZ();
    var step = -left * spacing;

    if (arrowsCount > 1)
    {
        spawnPosition += left * spacing * (arrowsCount - 1) / 2f;
    }

    for (int i = 0; i < arrowsCount; i++)
    {
        var position = spawnPosition + step * i;

        var projectile = StageController.ProjectilesManager.GetProjectile<SimpleProjectile>(projectilePrefab);
        projectile.transform.position = position;

        var spreadAngle = player.Stats.ArrowSpreadStat;
        projectile.transform.forward = Quaternion.Euler(0, Random.Range(-1f, 1f) * spreadAngle, 0) * direction;

        projectile.SetBounceData(player.Stats.ArrowBounceCountStat, player.Stats.ArrowBounceDamageStat);
        projectile.SetRicochetData(player.Stats.ArrowRicochetCountStat, player.Stats.ArrowRicochetDamageStat);
        projectile.IsPiercingEnabled = player.IsPiercingArrowEnabled;

        projectile.DamageWithDistanceMultiplier = player.DistanceDamageMultiplierCurve;
        projectile.IgnoresObstacles = player.ProjectilesIgnoreObstacles;
        projectile.Magnetism = player.Stats.MagnetismStat.Value;

        projectile.transform.localScale = Vector3.one * player.Stats.ArrowSizeStat;

        projectile.SplitCount = player.Stats.SplitArrowCountStat;
        projectile.SplitDamageMultiplier = player.Stats.SpliArrowDamageMultiplierStat;

        if (player.Stats.ArrowRangeStat.IsModified())
        {
            projectile.Lifetime = (player.Stats.ArrowRangeStat / projectile.Speed) * 0.8f;
        }

        if (appliedEffects.Count > 0)
        {
            projectile.ApplyStatusEffects(appliedEffects);

            var biggestMultiplier = 0f;
            for (int j = 0; j < appliedEffects.Count; j++)
            {
                var multiplier = player.Stats.GetArrowSpeedMultiplier(appliedEffects[j].Type);
                if (multiplier > biggestMultiplier)
                {
                    biggestMultiplier = multiplier;
                }
            }

            projectile.Speed *= biggestMultiplier;
        }

        if(Random.value * 100 < player.Stats.CritChanceStat)
        {
            projectile.IsCriticalHit = true;
            damage *= player.Stats.CritDamageMultiplierStat;
        }

        projectile.Launch(damage);

        projectile.Target = target;

        if(shootParticle != null) shootParticle.Play();
    }
}
