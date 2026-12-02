// Vial Cascade（水色归瓶） · LevelManager.OnClickHolder
// 倒水过程中忽略再次点击。目标要么是空试管，要么顶层同色且未装满。
private void OnClickHolder(Holder holder)
{
    if(IsTransfer)
        return;


    var pendingHolder = _holders.FirstOrDefault(h => h.IsPending);

    if (pendingHolder != null && pendingHolder != holder)
    {
        if (holder.TopLiquid == null ||
            (pendingHolder.TopLiquid.GroupId == holder.TopLiquid.GroupId && !holder.IsFull ))
        {

            _undoStack.Push(new MoveData
            {
                FromHolder = pendingHolder,
                ToHolder = holder,
                FromSnapshot = pendingHolder.Snapshot(),
                ToSnapshot = holder.Snapshot()
            });
            IsTransfer = true;
            StartCoroutine(SimpleCoroutine.CoroutineEnumerator(pendingHolder.MoveAndTransferLiquid(holder, CheckAndGameOver),()=>
            {
                IsTransfer = false;

            }));
        }
        else
        {
            pendingHolder.ClearPending();
            holder.StartPending();
        }
    }
    else if (holder.Liquids.Any())
    {
        if (!holder.IsPending)
            holder.StartPending();
        else
        {
            holder.ClearPending();
        }
    }
}
