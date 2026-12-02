// Tap Away Puzzle · 箭头方块解谜 · TileElement.MoveTile
// 移动开始先关闭方块碰撞，时长按移动距离线性增加。
public void MoveTile()
{
    collider.enabled = false;
    FindNearestCell();
    // Debug.Log("Move Tile " + currentDirection + " Distance " + targetDistance);

    //if (nextSaw != null)
    //    return;

    if (targetDistance > 0)
    {
        if (rotatorParent != null)
        {
            //Debug.Log("RELEASE TILE IN ROTATOR");
            rotatorParent.rootHandList[handIndexInRotator].ReleaseTileNode(nodeIndexInRotator);
            rotatorParent = null;
        }
    }
    if (tileHolder != null)
    {
        StartCoroutine(PlayDustVfx());
        transform.SetParent(tileHolder.transform);

        transform.DOLocalMove(Vector3.zero, 0.1f * targetDistance).SetEase(Ease.Linear).OnComplete(() =>
        {
            collider.enabled = true;
            Bounce();
            DamageToNeighborCell();
            AudioManager.instance.bounceSound.Play();
        });
    }

}
