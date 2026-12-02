// 益智类游戏模板 · Puzzle Lab Workshop · BoltMover.TryToRemoveBolt
// 使用移除道具时先清掉子螺帽并移除螺柱，普通点击只允许移除已经没有螺帽的螺柱。
public void TryToRemoveBolt()
{
    if (SkillButton.currentlyUsingSkill != null &&
(SkillButton.currentlyUsingSkill.skillType == SkillButton.SkillType.NutsRemoveBolts))
    {
        foreach (NutMoveOnBolt nut in GetComponentsInChildren<NutMoveOnBolt>())
            nut.Explode();

        SkillButton.currentlyUsingSkill.RemovedBolt();
        StartCoroutine(RemoveBolt());
        return;
    }

    if (!canClickOnBolt)
        return;

    canClickOnBolt = false;

    if (transform.GetComponentInChildren<NutMoveOnBolt>() == null)
        StartCoroutine(RemoveBolt());
    else
        StartCoroutine(FailRemovingBolt());
}
