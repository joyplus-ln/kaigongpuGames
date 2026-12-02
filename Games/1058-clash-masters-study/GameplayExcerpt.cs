// Clash Masters · 队伍跑酷 · BonusUtils.GetRunnersAmountToAdd
// 乘法门只返回增量，要从当前人数乘以倍率的结果里扣掉原来的人数。
public static int GetRunnersAmountToAdd(int currentRunnersAmount, Bonus bonus)
{
    switch(bonus.GetBonusType())
    {
        case BonusType.Add:
            return bonus.GetValue();

        case BonusType.Multiply:
            return (currentRunnersAmount * bonus.GetValue()) - currentRunnersAmount;
    }

    return 0;
}
