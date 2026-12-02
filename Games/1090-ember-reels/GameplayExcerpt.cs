// Ember Reels · 余烬转轮 · WinController.SearchWinSymbols
// 只有符号数量与散布奖表的正数条目完全相等时，才建立对应的奖励结果。
internal void SearchWinSymbols()
{
    foreach (var lb in linesController.Lines)
    {
        if (lb.IsSelected)
        {
            lb.FindWin(payTable);
        }
    }

    // search scatters
    scatterWinSymbols = new List<SlotSymbol>();
    List<SlotSymbol> scatterSymbolsTemp = new List<SlotSymbol>();
    scatterWin = null;
    foreach (var item in slotGroupsBeh)
    {
        if (!item.HasSymbolInAnyRayCaster(scatter_id, ref scatterSymbolsTemp))
        {

        }
        else
        {
            scatterWinSymbols.AddRange(scatterSymbolsTemp);
        }
    }

    if (useScatter)
        foreach (var item in scatterPayTable)
        {
            if (item.scattersCount > 0 && item.scattersCount == scatterWinSymbols.Count)
            {
                scatterWin = new WinData(scatterWinSymbols, item.freeSpins, item.pay, item.payMult, item.freeSpinsMult, item.WinEvent);
            }
        }
    if (scatterWin == null) scatterWinSymbols = new List<SlotSymbol>();
}
