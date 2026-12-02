// War of Ships.io · 战舰大作战 · Controll.FindTarget
// 候选距离要小于初始距离上限和 1.15 倍攻击距离，找到新目标才通知炮台。
void FindTarget(float tempDist){
    if (allPlayers.Length <= 1) allPlayers = GameObject.FindGameObjectsWithTag("Player");
      bool newTarget = false;
      float dist = tempDist;
      float distTemp = 999;
      foreach (GameObject pl in allPlayers){
        if (pl != gameObject && pl != null){
            distTemp = Vector3.Distance(transform.position, pl.transform.position);
            if ( attackRange*1.15f > distTemp){
              if (distTemp < dist){
                  dist = distTemp;
                  targetPlayer = pl;
                  newTarget = true;
               }
            }
        }
      }
      if (newTarget) Cannons.GetComponent<Cannons>().SetTargetCannons(targetPlayer);
}
