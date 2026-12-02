// Mossgate Rush（墓门突围） · UnitParkingState.SelectDirection
// 纵向单位仅响应前后输入，横向仅响应左右输入，没有有效滑动指令时停止移动。
private void SelectDirection(ESwipeSide eSwipeSide)
{
    if (eSwipeSide == ESwipeSide.None)
    {
        StopMove();
        return;
    }

    if (_unit.SwipeDirection == ESwipeDirection.Vertical)
    {
        switch (eSwipeSide)
        {
            case ESwipeSide.Back:
                Move(Vector3.back);
                return;
            case ESwipeSide.Forward:
                Move(Vector3.forward);
                return;
        }
    }

    if (_unit.SwipeDirection == ESwipeDirection.Horizontal)
    {
        switch (eSwipeSide)
        {
            case ESwipeSide.Left:
                Move(Vector3.left);
                return;
            case ESwipeSide.Right:
                Move(Vector3.right);
                return;
        }
    }
}
