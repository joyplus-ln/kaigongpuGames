// Brew Tray · 咖啡托盘 · BoardManager.ProcessCupQueue
// 拿不到匹配槽或托盘空孔时保留队首，装满托盘后释放它占用的槽位。
public IEnumerator ProcessCupQueue()
{
    processCupDone = false;
    CupModel cup = cupQueue[0];

    BoardSlot targetSlot = FindSlotForCup(cup);
    if (targetSlot == null)
    {
        processCupDone = true;
        CheckOutOfSpace();
        yield break;
    }

    PlaceModel targetTray = targetSlot.placedTray;
    Transform emptyHole = targetTray.GetFirstEmptyHole();
    if (emptyHole == null)
    {
        processCupDone = true;
        CheckOutOfSpace();
        yield break;
    }

    if (targetTray.IsFull())
    {
        targetSlot.SetOccupied(false);
    }
    cupQueue.RemoveAt(0);
    removedCupsCount++;
    cup.transform.DOKill();
    cup.SetSortingOrder(10003);

    // Set state to PLAYING when cup starts moving
    currentBoardState = BOARD_STATE.PLAYING;
    UpdateBoosterButtonStates();

    cup.transform.DOScale(Vector3.one * 0.75f, 0.1f).SetEase(Ease.InOutQuad);
    Vector3 startPos = cup.transform.position;
    Vector3 midPoint = (startPos + emptyHole.position) / 2 + new Vector3(0, 0.0f, 1.0f);
    Vector3[] path = { startPos, midPoint, emptyHole.position };
    targetTray.FillHole(emptyHole, cup);
    cup.SetSortingOrderInJump();
    SoundManager.Instance.PlaySFX(SoundManager.Instance.cupJumpClip);
    bool cupAnimationFinished = false;
    remainCupsCount--;
    GameManager.Instance.SaveActionForUndo(new UndoAction(targetSlot.placedTray, cup, targetSlot));
    cup.transform.DOPath(path, 0.2f, PathType.CatmullRom).SetEase(Ease.InOutCubic).OnComplete(() =>
    {
        VibrationManager.Instance.Vibrate();
        UpdateCupLeftDisplay();
        targetTray.FinalizeCupPlacement(emptyHole, cup);
        targetTray.SortCupsOnTray();
        if (targetTray.IsFull())
        {
            targetTray.DestroyTrayWithEffect();
            targetSlot.SetOccupied(false);
        }
        cupAnimationFinished = true;

        // Set state to IDLE after cup movement completes
        currentBoardState = BOARD_STATE.IDLE;
        UpdateBoosterButtonStates();
    });
    yield return new WaitUntil(() => cupAnimationFinished);
    MoveQueue();
}
