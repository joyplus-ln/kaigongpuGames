// Mint Relay · 硬币分堆与合成 · StackMain.MoveToThisStack
// 每向目标堆添加一枚就从源堆取走一枚，移动结束后再检查目标堆的合并条件。
private void MoveToThisStack()
{
    int _moveCoins = FindCoinsToMove();
    int _stacked = stackedCoins.Count;
    int _tarStacked = UiManager.Instance.gameManager.selectedStack.stackedCoins.Count - UiManager.Instance.gameManager.selectedCoinNumber;
    for (int i = _moveCoins; i > 0; i--)
    {
        int _coinAt = i + _stacked;
        //Debug.Log(_tarStacked + i + " Tar: " + _tarStacked + " No: " + i);
        AddCoinAt(UiManager.Instance.gameManager.selectedCoinNo, false, UiManager.Instance.gameManager.moveSpeed + ((_moveCoins - i) * UiManager.Instance.gameManager.spawnSpeed), UiManager.Instance.gameManager.selectedStack.GetCoinPos(_tarStacked + i), _coinAt);
        UiManager.Instance.gameManager.selectedStack.MoveFromThisStack();
    }
    UiManager.Instance.gameManager.selectedStack.DeselectCoins();
    UiManager.Instance.gameManager.isSelected = false;
    UiManager.Instance.gameManager.selectedStack = null;

    CheckAllCoins();

    AudioManager.Instance.MakeVibrate(VibrationType.Low);
}
