// 组队突突突 · Patrol Squad Workshop · LevelController.OnPlayerExitLevel
// 切房时先禁用移动，等新房间的导航网格就绪再恢复控制。
public static void OnPlayerExitLevel()
{
    if (isExitEntered) return;

    isExitEntered = true;

    OnPlayerExitLevelEvent?.Invoke();

    characterBehaviour.MoveForwardAndDisable(0.3f);

    Control.DisableMovementControl();

    currentRoomIndex++;

    currentLevelData.OnRoomLeaved();

    if (currentLevelData.Rooms.IsInRange(currentRoomIndex))
    {
        Overlay.Show(0.3f, () =>
        {
            uiGame.UpdateReachedRoomUI(currentRoomIndex);

            ActiveRoom.Unload();

            NavMeshController.Reset();

            LoadRoom(currentRoomIndex);

            NavMeshController.InvokeOrSubscribe(new NavMeshCallback(delegate
            {
                Control.EnableMovementControl();

                characterBehaviour.Activate();
                characterBehaviour.ActivateAgent();
                ActiveRoom.ActivateEnemies();
            }));

            Overlay.Hide(0.3f, null);
        });
    }
    else
    {
        uiGame.UpdateReachedRoomUI(currentRoomIndex);

        OnLevelCompleted();
    }
}
