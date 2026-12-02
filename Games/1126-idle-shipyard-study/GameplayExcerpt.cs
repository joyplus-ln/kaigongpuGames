// Idle Shipyard · 放置造船厂 · DataManager.GetIncomeFromOtherMap
// 先汇总各地图的基础工位和雇用主管的额外工位，再用同一口径减去当前地图。
public float GetIncomeFromOtherMap(int map)
{
    float income = 0;
    for (int i = 0; i < numMapUnlocked; i++)
    {
        income += GetFormulaIncome(listUpgradeIncome[listLevelEarning[3 * i]][3 * i],
        upgradeDatas.Upgrade_Worker[listLevelWorker[3 * i]].worker,
        upgradeDatas.Upgrade_Speed[listLevelSpeed[3 * i]].speed);
        if (listOperatorUnlock[1 + 3 * i] == 1)
        {
            income += GetFormulaIncome(listUpgradeIncome[listLevelEarning[1 + 3 * i]][1 + 3 * i],
            upgradeDatas.Upgrade_Worker[listLevelWorker[1 + 3 * i]].worker,
            upgradeDatas.Upgrade_Speed[listLevelSpeed[1 + 3 * i]].speed);
        }
        if (listOperatorUnlock[2 + 3 * i] == 1)
        {
            income += GetFormulaIncome(listUpgradeIncome[listLevelEarning[2 + 3 * i]][2 + 3 * i],
            upgradeDatas.Upgrade_Worker[listLevelWorker[2 + 3 * i]].worker,
            upgradeDatas.Upgrade_Speed[listLevelSpeed[2 + 3 * i]].speed);
        }
    }

    income -= GetFormulaIncome(listUpgradeIncome[listLevelEarning[3 * map]][3 * map],
        upgradeDatas.Upgrade_Worker[listLevelWorker[3 * map]].worker,
        upgradeDatas.Upgrade_Speed[listLevelSpeed[3 * map]].speed);
    if (listOperatorUnlock[1 + 3 * map] == 1)
    {
        income -= GetFormulaIncome(listUpgradeIncome[listLevelEarning[1 + 3 * map]][1 + 3 * map],
        upgradeDatas.Upgrade_Worker[listLevelWorker[1 + 3 * map]].worker,
        upgradeDatas.Upgrade_Speed[listLevelSpeed[1 + 3 * map]].speed);
    }
    if (listOperatorUnlock[2 + 3 * map] == 1)
    {
        income -= GetFormulaIncome(listUpgradeIncome[listLevelEarning[2 + 3 * map]][2 + 3 * map],
        upgradeDatas.Upgrade_Worker[listLevelWorker[2 + 3 * map]].worker,
        upgradeDatas.Upgrade_Speed[listLevelSpeed[2 + 3 * map]].speed);
    }
    return income;
}
