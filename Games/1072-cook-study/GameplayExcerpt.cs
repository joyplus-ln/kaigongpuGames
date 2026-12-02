// 烹饪大师 · Kitchen Service Workshop · LevelController.IsOrderWaiting
// 先扫描尚未完成的主订单，找不到匹配时才搜索等待状态的组合订单，并记录命中的子订单下标。
public bool IsOrderWaiting(ObjectType _objectType, JuiceMachine _juiceMachine = null)
{
    bool _yesNo = false;
    clickedSubOrderNo = -1;
    for (int i = 0; i < allOrders.Length; i++)
    {
        if (allOrders[i].orderStatus == OrderStatus.Waiting && !allOrders[i].orderCompleted)
        {
            if (allOrders[i].coockBase == _objectType)
            {
                _yesNo = true;
                clickedOrderNo = i;
                return _yesNo;

            }
        }
    }
    if (!_yesNo)
        for (int i = 0; i < allOrders.Length; i++)
        {
            if (allOrders[i].orderStatus == OrderStatus.Waiting && allOrders[i].multiOrder)
            {
                for (int j = 0; j < allOrders[i].allMultiOrders.Length; j++)
                {
                    if (allOrders[i].allMultiOrders[j].coockBase == _objectType && !allOrders[i].allMultiOrders[j].orderCompleted)
                    {
                        _yesNo = true;
                        clickedOrderNo = i;
                        clickedSubOrderNo = j;
                        return _yesNo;
                    }
                }
            }
        }

    return _yesNo;
}
