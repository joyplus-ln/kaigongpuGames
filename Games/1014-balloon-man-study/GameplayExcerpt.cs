// 神偷模拟器 · Balloon Vault Workshop · MoneyCollector.Collect
// 摆放顺序是先横排、再向前一排、再往上一层，超过高度就回到起点并记录溢出。
public void Collect(Money money)
{
    money.MoveToCollector(transform, _curMoneyPoint, Collected, _moveVerticalTrajectory, _moveHorizontalTrajectory, _limitExceeded);

    Vector3 boundsSize = money.GetBoundsSize() / money.transform.lossyScale.x;
    Vector3 localPos = _curMoneyPoint + Vector3.right * boundsSize.x;

    if(localPos.x > _maxMoneyPoint.x)
    {
        localPos = _curMoneyPoint + Vector3.forward * boundsSize.z;
        localPos.x = _minMoneyPoint.x;
    }

    if(localPos.z > _maxMoneyPoint.z)
    {
        localPos = new Vector3(_minMoneyPoint.x, _curMoneyPoint.y + boundsSize.y, _minMoneyPoint.z);
    }

    if (localPos.y > _maxMoneyPoint.y)
    {
        localPos = _minMoneyPoint;
        _limitExceeded = true;
    }

    _curMoneyPoint = localPos;
}
