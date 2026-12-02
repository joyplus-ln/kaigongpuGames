// Monopol · 大富翁棋盘本地研究 · DeckOfCards.HasReadCard
// 金额卡应用奖励倍率，地点卡只有满足经过起点奖励条件时才额外发放金币。
public void HasReadCard(int multiplierRewardForMoney = 1)
{
    //Remove card
    topCard.gameObject.SetActive(false);

    switch (tempCard.cardType)
    {
        case CardScriptableObject.CardType.Money:
            MoneyManager.Instance.AddMoney(tempCard.moneyAmount * multiplierRewardForMoney);
            SpawnMoney(tempCard.moneyAmount * multiplierRewardForMoney);
            break;

        case CardScriptableObject.CardType.Area:
            Transform jumpToThisArea = AreaSpawner.Instance.GetAreaByName(tempCard.areaName);
            if (tempCard.canCollectMoneyForPassingGo)
            {
                Debug.Log("AREA1:" + MovePlayer.Instance.GetTempAreaTransform().name + "__AREA2:" + jumpToThisArea.name);
                if (MovePlayer.Instance.GetTempAreaTransform().GetSiblingIndex() < jumpToThisArea.GetSiblingIndex())
                {
                    MoneyManager.Instance.AddMoney(100);
                    SpawnMoney(100);
                }
            }

            MovePlayer.Instance.DoJumpToArea(jumpToThisArea);

            break;
    }

    CubesThrower.Instance.CanThrowDicesAgain(1f);
}
