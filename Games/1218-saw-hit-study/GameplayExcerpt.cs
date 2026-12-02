// 电锯英雄 · Saw Arcade Workshop · TargetingSaw.RetargetCoroutine
// 预警后先记下玩家的位置与方向，再把锯的目标设到该点前方三单位。
private IEnumerator RetargetCoroutine()
{
    while (true)
    {
        if (timeOffset > 0)
        {
            yield return new WaitForSeconds(timeOffset);
        }

        yield return new WaitForSeconds(retargetInterval / 3 * 2);
        rb.transform.DOScale(originalScale * 1.2f, .2f);
        attackWarning.gameObject.SetActive(true);
        yield return new WaitForSeconds(retargetInterval / 3);
        var t = playerCharacterTransform.position;
        var dir = (t - rb.position).normalized;
        yield return new WaitForSeconds(.15f);
        currentTarget = t + dir * 3f;
        yield return new WaitForSeconds(.15f);
        attackWarning.gameObject.SetActive(false);
        rb.transform.DOScale(originalScale, .2f);
    }
}
