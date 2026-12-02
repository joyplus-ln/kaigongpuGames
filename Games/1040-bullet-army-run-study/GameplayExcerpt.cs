// Bullet Army Run · 百弹齐发 · ShooterGateElement.UpdateValueOnShoot
// 每次命中增加 5 点，分裂门同时推进遮罩和命中计数，第三次命中时启用分裂。
public void UpdateValueOnShoot()
{
    value += 5;
    valueText.text = "+" + value;
    _animator.SetTrigger("Shake");

    if (shooterGateType == ShooterGateType.Split)
    {
        _splitCounter++;
        splitMask.position += Vector3.up * _splitMaskPosInc;
        if (_splitCounter >= 3) splitActivated = true;
    }
}
