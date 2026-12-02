// Rescue Hero · HeadStick.OnTriggerEnter2D
// 符合阻挡检测条件时先清零当前针的速度，再标记为回退。
private void OnTriggerEnter2D(Collider2D collision)
{
    if (!continueDetect && collision.gameObject.tag == Utils.TAG_STICKBARRIE)
    {
        if (stickBarrier.beginMove)
        {
            stickBarrier._rig2D.linearVelocity = Vector2.zero;
            stickBarrier.moveBack = true;
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySound(SoundManager.Instance.acFoundOtherStick);
            }
        }
    }
}
