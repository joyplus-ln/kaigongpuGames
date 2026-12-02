// Idle Counter Terrorists · 小队放置策略 · UnitView.GetClosestUnit
// 仅距离严格小于当前最小值和武器射程的候选能替换目标，死亡事件会清理已登记目标。
public virtual Transform GetClosestUnit(List<Transform> unitTransforms)
{
    minDist = Mathf.Infinity;
    if (unitTransforms.Count > 0)
    {
        foreach (Transform temp in unitTransforms)
        {
            if (temp)
            {
                float dist = Vector3.Distance(temp.position, transform.position);
                if (dist < minDist && dist < weaponController.model.GetRangeOfFire())
                {
                    _target = temp;
                    _target.GetComponent<UnitView>().model.ON_DIED += SetTargetNull;
                    minDist = dist;
                }
            }

        }
    }
    return _target;
}
