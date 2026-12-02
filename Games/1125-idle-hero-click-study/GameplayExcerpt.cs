// 英雄无敌挂机 · Forge Vanguard Workshop · FieldAttackScript.EnemyDamage
// 先单独判定是否命中，再根据神器提供的暴击机会决定扣除常规伤害或暴击伤害。
public void EnemyDamage()
{
    subHeroDamageMiss = Random.Range(0, subHeroDamageChanceMax);

    subHerocriticalChance = Random.Range(0, subHeroDamageChanceMax);
    subHerocriticalAttackChance = artifactScript.InevitableVictoryTotalValue; //critical artifact chance



    if (subHeroDamageMiss >= subHeroDamageChanceCurrent)
    {
        missedAttack = true;
        subHerocriticalAttacked = false;
        Instantiate(SubHeroDamageTextObj, SubHeroDamageSpawnPos.transform.position, SubHeroDamageSpawnPos.rotation);
    }
    else if (subHerocriticalChance > subHerocriticalAttackChance)
    {
        missedAttack = false;
        subHerocriticalAttacked = false;
        AttackDamage = Mathf.Round(AttackDamage);
        MainEnemyStats.EnemyHealthValue -= AttackDamage;
        MainEnemyStats.EnemyHealthCheckReduction();
        Instantiate(SubHeroDamageTextObj, SubHeroDamageSpawnPos.transform.position, SubHeroDamageSpawnPos.rotation);
    }
    else if (subHerocriticalChance <= subHerocriticalAttackChance)
    {
        missedAttack = false;

        if(subHerocriticalAttackChance == 0)
        {
            subHerocriticalAttacked = false;
            AttackDamage = Mathf.Round(AttackDamage);
            MainEnemyStats.EnemyHealthValue -= AttackDamage;
        }
        else
        {
            subHerocriticalAttacked = true;
            AttackDamage =  subHerocriticalDamage;
            MainEnemyStats.EnemyHealthValue -= subHerocriticalDamage;
        }

        MainEnemyStats.EnemyHealthCheckReduction();
        Instantiate(SubHeroDamageTextObj, SubHeroDamageSpawnPos.transform.position, SubHeroDamageSpawnPos.rotation);
        CheckDamageManualUpdate();
    }



}
