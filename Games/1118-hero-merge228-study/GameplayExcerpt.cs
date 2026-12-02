// 英雄救公主 · Tower Merge Workshop · Player.AttackByEvent
// 房间仍有敌人、道具或救援目标时继续搜索，只在当前塔全清后检查下一座塔或胜利条件。
private void AttackByEvent()
{
    var room = levelMap.visitTower.RoomContainPlayer(this);
    if (room != null && (!room.IsClearEnemyInRoom() || room.IsContaintItem() || room.IsContaintPrincess()))
    {
        StartSearchingTurn();
        SearchingTarget();
        return;
    }

    StartDragTurn();
    if (levelMap.visitTower.IsClearTower())
    {
        if (levelMap.hasNewVisitTower)
        {
            levelMap.ChangeToNewVisitTower();
        }
        else if (IsWinCondition(levelMap.condition))
        {
            PlayWin(true);
            GameController.Instance.OnWinLevel();
        }
    }
}
