// 热血地牢 · Dungeon Raid Workshop · EnemyDamage.Hit
// 护甲只抵消基础伤害，元素伤害和暴击随后并入总量，总伤害最低为一。
void  Hit ( Damage damage ) {
    damage.damage -= enemyScript.enemy.armor.value;
    int damageFull = damage.damage + damage.damageElemental + damage.crit;
    if (damageFull < 1) damageFull = 1;
    if (damage.isSpell) enemyScript.animator.SetBool("knock", true);
    else {
        if(enemyScript.enemyType == EnemyScript.EnemyType.skelet || enemyScript.enemyType == EnemyScript.EnemyType.archer) enemyScript.animator.SetBool("hit", true);
    } 
    if (damage.spellID > 0){
        pS = enemyScript.enemyManager.spellHit[damage.spellID - 1];
    }else{
        if ( damage.damageElemental <= 0 ){
            pS = enemyScript.enemyManager.hitParticle[0];
        }
        else{
            int i = damage.elementalType;
            pS = enemyScript.enemyManager.magicHit[i];
            enemyScript.audioManager.SwordMagicDamage(i);
        }
    }
    pS.transform.position = transform.position + (Vector3.up * 1.5f);
    pS.Play();
    enemyScript.audioManager.EnemyDamage();
    enemyScript.enemy.helth.value -= damageFull;
    if (GamePlayManager.level.levelType == Level.LevelType.bossLevel) {
        if (enemyScript.enemyType == EnemyScript.EnemyType.boss)
            StartCoroutine(GamePlayManager.UpdateValue((float)enemyScript.enemy.helth.value / (float)enemyScript.enemy.mainHelth));
    }
    else if (GamePlayManager.level.levelType == Level.LevelType.demonLevel) {
        if (enemyScript.enemyType == EnemyScript.EnemyType.demon)
            StartCoroutine(GamePlayManager.UpdateValue((float)enemyScript.enemy.helth.value / (float)enemyScript.enemy.mainHelth));
    }
    if ( enemyScript.enemy.helth.value <= 0 ){
        enemyScript.playerManager.playerBar.CheckExperience(enemyScript.enemy.experiance);
        if (GamePlayManager.level.levelType == Level.LevelType.arena) StartCoroutine(GamePlayManager.UpdateValue((float)(GamePlayManager.enemysOfWave - GamePlayManager.leftEnemiesArena) / (float)GamePlayManager.enemysOfWave));
        StartCoroutine(Death());
    } 
}
