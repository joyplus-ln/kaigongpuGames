// Orchard Spiral（果盘螺旋塔） · Ball.OnCollisionEnter
// 关卡已结束、接触法线表示侧碰或从下方碰到时都跳过反弹处理。
private void OnCollisionEnter(Collision collision)
{
    if (_isLevelComplete) return;

    if (collision.gameObject.CompareTag("Ground"))
    {
        if (Math.Abs(collision.GetContact(0).normal.x) >= .9f || collision.GetContact(0).normal.y < -0.1f)
            return;

        if (_onPower) DestroyGroundSet(collision.collider);

        Jump();
        SpawnSplat(collision);
        _splatEffect.Play();

        if (!_preventCollidingTwice)
        {
            _preventCollidingTwice = true;
            _soundController.PlayAudio(AudioType.BallBounce);
        };
    }
}
