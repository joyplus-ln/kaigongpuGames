// Water Puzzle · 彩色液体排序 · Holder.MoveAndTransferLiquid
// 本次转移量取源试管顶层液量与目标剩余容量的较小值。
public IEnumerator MoveAndTransferLiquid(Holder holder,Action onLiquidTransferComplete=null)
{
    IsPending = false;

    var deliverAbsAngle = 82;
    var deliverTopPosition = holder.transform.TransformPoint(5 * Vector3.up);


    if(holder.IsFull || !_liquids.Any() || holder.Liquids.Any() && holder.Liquids.Last().GroupId != Liquids.Last().GroupId)
    {
        yield break;
    }

    yield return MoveNearToHolderForTransfer(holder);

    var isRightSide = holder.transform.position.x > transform.position.x;
    var sidePoint = isRightSide ? _rightSideDeliverPoint : _leftSideDeliverPoint;
    var deliverAngle = isRightSide ? -deliverAbsAngle : deliverAbsAngle;

    var relativePoint = transform.position - sidePoint.position;
    var rotatedRelativePoint = Quaternion.AngleAxis(deliverAngle, Vector3.forward) * relativePoint;

    var targetHolderPoint = rotatedRelativePoint + deliverTopPosition;
    var targetHolderRotation = Quaternion.AngleAxis(deliverAngle, Vector3.forward);

    var startPoint = transform.position;
    var startRotation = transform.rotation;

    var thisLiquid = _liquids.Last();

    yield return SimpleCoroutine.MoveTowardsEnumerator(onCallOnFrame: n =>
    {
        transform.position = Vector3.Lerp(startPoint, targetHolderPoint, n);
        transform.rotation = Quaternion.Lerp(startRotation, targetHolderRotation, n);
    }, speed: 2);

    var thisLiquidStartValue = thisLiquid.Value;
    var transferValue = Mathf.Min(thisLiquid.Value,holder.MAXValue - holder.CurrentTotal);


    if (holder.Liquids.LastOrDefault() == null)
    {
        holder.AddLiquid(thisLiquid.GroupId);
    }

    var targetLiquid = holder.Liquids.Last();
    var targetLiquidStartValue = targetLiquid.Value;

    _liquidLine.transform.position = sidePoint.position;
    _liquidLine.gameObject.SetActive(true);
    _liquidLine.transform.localScale =
        _liquidLine.transform.localScale.WithY(sidePoint.transform.position.y - holder.transform.position.y);
    _liquidLine.color = thisLiquid.Renderer.color;
    _liquidLine.transform.rotation = Quaternion.identity;
    _audio.clip = _liquidTransferClip;
    _audio.Play();
    _audio.volume = transferValue / 5;
    yield return SimpleCoroutine.MoveTowardsEnumerator(onCallOnFrame: n =>
    {
        thisLiquid.Value = Mathf.Lerp(thisLiquidStartValue, thisLiquidStartValue - transferValue, n);
        targetLiquid.Value = Mathf.Lerp(targetLiquidStartValue, targetLiquidStartValue + transferValue, n);
    }, speed: 2);

    if (thisLiquid.Value <= 0.05f)
    {
        _liquids.Remove(thisLiquid);
        Destroy(thisLiquid.gameObject);
    }
    else
    {
        thisLiquid.Value = Mathf.RoundToInt(thisLiquid.Value);
    }
    _audio.Stop();
    _liquidLine.gameObject.SetActive(false);
    targetLiquid.Value = Mathf.RoundToInt(targetLiquid.Value);
    onLiquidTransferComplete?.Invoke();
    yield return SimpleCoroutine.MoveTowardsEnumerator(onCallOnFrame: n =>
    {
        transform.position = Vector3.Lerp(targetHolderPoint, startPoint, n);
        transform.rotation = Quaternion.Lerp(targetHolderRotation, startRotation, n);
    }, speed: 2);

    yield return ReturnToOriginalPoint();
    IsFront = false;

}
