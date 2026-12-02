// Park Inc · 停车场挪车 · MovableController.TryMove
// 碰撞位移期间忽略新输入，零度或一百八十度沿纵轴，其余角度沿横轴。
public void TryMove(Vector2 delta)
{
    if (isCollisionMovement)
        return;

    if (Data.Angle % 180 == 0)
    {
        movementDirection = Vector3.forward;
        if (delta.y > 0)
        {
            movementDirection *= -1;
        }
    }
    else
    {
        movementDirection = Vector3.right;
        if (delta.x > 0)
        {
            movementDirection *= -1;
        }
    }


    isMovingBackwards = movementDirection != transform.forward;

    speed = 0;
    isMoving = true;
    StartCoroutine(Shine());
    GameAudioController.VibrateShort();
}
