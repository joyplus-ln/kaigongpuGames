// Idle Tower Defense · 放置塔防 · TurretController.Damage
// 护盾足以覆盖整次攻击时只扣护盾，否则进入生命扣减分支，生命清零后触发死亡。
public void Damage(float damage)
{
    if (GameManager.instance.currentState == GameManager.GAME_STATE.GAME_OVER)
        return;
    if (GameManager.instance.currentState == GameManager.GAME_STATE.WIN)
        return;

    if (ShieldHP - damage >= 0)
    {
        ShieldHP -= damage;

        if (ShieldHP <= 0.0f)
            shieldFx.Stop();

        return;
    }

    if (HP - damage > 0)
    {
        HP -= damage;

    }
    else
    {
        HP = 0.0f;
        Die();
    }

    if(HP <= 0.3f * HPMax)
    {
        int randomFx = Random.Range(0, 3);
        if (randomFx == 1)
            dustFx.Play();
    }

    UpdateHP();
}
