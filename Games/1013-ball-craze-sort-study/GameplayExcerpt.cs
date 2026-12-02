// Ball Craze: Sort Game · 颜色传送带分类 · TrayHolder.FindTrayWithColor
// 空托盘位不参与匹配，已放入的托盘必须同时符合颜色一致且内部仍有空格。
public Tray FindTrayWithColor(ECoffeeColor eCoffeeColor)
{
    foreach (var tray in barSlots.Values)
    {
        if (tray == null) continue;

        if (tray.typeOfCoffee == eCoffeeColor && tray.traySlots.Any(slot => slot.Value == null))
        {
            return tray;
        }
    }

    return null;
}
