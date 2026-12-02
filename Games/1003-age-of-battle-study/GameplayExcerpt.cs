// Age of Battle · 我们是战士 · UnitController.DecissionAttackOrGo
// 目标失效就重新寻找，没有找到时继续前进，近战普通目标较远时切到追击状态。
private bool DecissionAttackOrGo()
{
    bool decissionAttack = false;

    if (currentTarget != null)
    {
        if (currentTarget.Hp <= 0.0f || currentTarget.currentState == UNIT_STATE.DIE)
        {
            currentTarget = LoadTarget();
        }

        else
            decissionAttack = true;
    }
    else
        currentTarget = LoadTarget();

    if (currentTarget == null)
        GoForward();
    else
    {
        Vector3 targetPos = currentTarget.transform.position;
        Vector3 currentPos = transform.position;
        float distance = Vector3.Distance(currentPos, targetPos);

        if (currentAttackType == ATTACK_TYPE.MELEE)
        {
            if (currentTarget.currentUnitType == UNIT_TYPE.TOWER_ENEMY || currentTarget.currentUnitType == UNIT_TYPE.TOWER_WARRIOR)
                decissionAttack = true;
            else
            {
                if (distance > attackDistance)
                    currentState = UNIT_STATE.WALK_MOVE_TO_TARGET;
                else
                    decissionAttack = true;
            }


        }

        else if (currentAttackType == ATTACK_TYPE.RANGE)
        {
            //if (distance <= trackingDistance)
            decissionAttack = true;
        }
    }

    return decissionAttack;
}
