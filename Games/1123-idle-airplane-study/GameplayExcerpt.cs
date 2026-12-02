// Idle Airplane Tycoon · 放置机场 · WorkerController.CoWaitCompleteLowPart
// 先等到达动画完成，再按工序状态开启效果，调用零件完成事件后收起效果并安排返程。
IEnumerator CoWaitCompleteLowPart(Tweener tweener)
{
    yield return tweener.WaitForCompletion();
    //yield return new WaitForSeconds(delay);
    anim.Play("worker2working");
    if (numEffect == 1)
    {
        effectObject.SetActive(true);
    }
    else
    {
        effectObject2.SetActive(true);
    }
    yield return new WaitForSeconds(1);
    GameManager.Instance.CompletePart(workZone, numPartWorking);
    yield return new WaitForSeconds(1);
    if (numEffect == 1)
    {
        effectObject.SetActive(false);
    }
    else
    {
        effectObject2.SetActive(false);
    }
    SetReturnFactory();
    anim.Play("worker2move");
    GameUIManager.Instance.InitMoney(gameObject, workZone);
}
