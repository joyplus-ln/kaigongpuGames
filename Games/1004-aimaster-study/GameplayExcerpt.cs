// 无敌香肠人派对 · Sausage Survival Master · Character.OnTriggerEnter_Finish
// 死亡角色和已完赛角色都跳过登记，获胜名单也会检查重复项。
public void OnTriggerEnter_Finish() {
    if (isAlive && !isFinish) {
        isFinish = true;
        if(!Form_Gameplay.ins.minigameManager.listCharsWon.Contains(this)) {
            Form_Gameplay.ins.minigameManager.hasCharFinishLine = true;
            Form_Gameplay.ins.minigameManager.listCharsWon.Add(this);
        }
    }
}
