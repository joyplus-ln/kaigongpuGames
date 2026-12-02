// Coilwatch Workshop · 蛇战塔防 · RocketTurretController.AttackTarget
// 每次发射反转炮口标记，并按当前攻击模式选择塔或士兵作为目标。
public override void AttackTarget()
{
    attackRate -= Time.deltaTime;
    if (attackRate < 0f)
    {
        attackRate = Utilities.CalculateRate(rocketParams.BulletPerMinute);

        muzzleIndex *= -1;

        if (muzzleIndex == -1)
        {
            //Spawn the left bullet
            RocketBulletController leftRocket = PoolManager.Instance.GetRocketBulletController();
            leftRocket.transform.position = leftMuzzle.transform.position;
            leftRocket.transform.forward = leftMuzzle.transform.forward;
            leftRocket.gameObject.SetActive(true);
            Transform target = AttackTower ? targetTower.transform : targetSoldier.transform;
            leftRocket.OnInit(target, rocketParams.DamageAmount);
        }

        if (muzzleIndex == 1)
        {
            //Spawn the right bullet
            RocketBulletController rightRocket = PoolManager.Instance.GetRocketBulletController();
            rightRocket.transform.position = rightMuzzle.transform.position;
            rightRocket.transform.forward = rightMuzzle.transform.forward;
            rightRocket.gameObject.SetActive(true);
            Transform target = AttackTower ? targetTower.transform : targetSoldier.transform;
            rightRocket.OnInit(target, rocketParams.DamageAmount);
        }


        //Play recoil effect
        StartCoroutine(CRRecoilEffect());
    }
}
