// Tap To Richest · 点击成富翁 · GameManagerOfBusiness.CollectMoneyButtonPressed
// 入账后立即清零待领取金额并关闭领取页面，后续点击不会重复计入同一笔收益。
public void CollectMoneyButtonPressed()
{
    CoinAdded(moneyPlus);
    moneyPlus = 0;
    WelcomeScreen.SetActive(false);
    SaveData();
}
