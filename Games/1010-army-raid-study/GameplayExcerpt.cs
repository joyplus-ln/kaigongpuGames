// 军队突袭 · Army Raid · WarriorStats.TakeDamage
// 首次归零时把单位移出战斗名单并停止导航，敌方单位退场另外奖励 5 金币。
public void TakeDamage(int value)
{
  Health -= value;
  HealthProgress.value = (float) Health / HealthStartValue;

  if (IsEnemy)
    CharacterMesh.material.mainTexture = ComponentsManager.BattleManager.CharacterTextures[1];
  else
    CharacterMesh.material.mainTexture = ComponentsManager.BattleManager.CharacterTextures[3];

  StartCoroutine(TakeDamageView());

  if (!IsDead)
    HealthProgress.gameObject.SetActive(true);

  if (Health <= 0 && !IsDead)
  {
    AgentAnimator.SetTrigger("death");
    ComponentsManager.StagesManager.GetCurrentStageItem.DeleteEnemyFromStageList(this.GetComponent<Warrior>());
    ComponentsManager.PlayerArmyManager.DeletePlayerFromStageList(this.GetComponent<Warrior>());

    ComponentsManager.BattleManager.CheckStatus();
    NavMeshAgent.isStopped = true;
    NavMeshAgent.enabled = false;
    GetComponent<CapsuleCollider>().enabled = false;
    InnerCapsuleCollider.SetActive(false);
    CharacterMesh.material = ComponentsManager.BattleManager.DeathMaterial;

    if (ShadowAnimator)
      ShadowAnimator.SetTrigger("Hide");

    if (IsEnemy)
    {
      GameObject _clone = Instantiate(ComponentsManager.BattleManager.GoldForDeadPrefab, transform.position,
        Quaternion.identity);
      ComponentsManager.PlayerWallet.AddMoney(5);
      ComponentsManager.GameUI.CoiAudioPlay();
      Destroy(_clone, 2);
    }

    Destroy(gameObject, 12);

    HealthProgress.gameObject.SetActive(false);
    IsDead = true;
  }
}
