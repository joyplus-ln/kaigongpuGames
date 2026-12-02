// Find It · 场景找物 · HiddenObj.HitHiddenObject
// 通过点击条件后才执行配置的动画、粒子或隐藏效果，最后调用目标点击事件。
private void HitHiddenObject()
{
    if (!isClickActionTrigger) return;

    if (AudioWhenClick != null)
    {
        LevelManager.PlayItemFx(AudioWhenClick);
    }

    if (EnableBGAnimation)
    {
        BgAnimationTransform.gameObject.SetActive(true);
        IsFound = true;
    }

    if (EnableParticleFx && ParticleFxPrefab != null)
    {
        var instance = Instantiate(ParticleFxPrefab, transform.position, Quaternion.identity, transform.parent);
        if (ParticleFxLifespan >= 0f)
        {
            Destroy(instance, ParticleFxLifespan);
        }
        IsFound = true;
    }

    if (HideWhenFound)
    {
        gameObject.SetActive(false);
        IsFound = true;
    }

    TargetClickAction?.Invoke();
}
