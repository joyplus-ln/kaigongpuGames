// Almost a Hero · Hero.TryUpgradeSkill
// 向下检查时，遇到装备不可升级、已经解锁或没有装备加成的节点就停止。
public void TryUpgradeSkill(int branchIndex, int skillIndex)
{
	if (this.CanUpgradeSkill(branchIndex, skillIndex))
	{
		this.numUnspentSkillPoints--;
		SkillTreeNode node = this.data.skillTree.branches[branchIndex][skillIndex];
		this.skillTreeProgressGained.branches[branchIndex][skillIndex]++;
		this.skillTreeProgressTotal.branches[branchIndex][skillIndex]++;
		int newLevel = this.skillTreeProgressTotal.branches[branchIndex][skillIndex];
		this.SetSkillTreeNodeLevel(node, newLevel);
		int num = this.skillTreeProgressTotal.branches[branchIndex].Length;
		for (int i = skillIndex + 1; i < num; i++)
		{
			if (!this.IsSkillUpgradableByGear(branchIndex, i))
			{
				break;
			}
			if (this.skillTreeProgressTotal.branches[branchIndex][i] >= 0)
			{
				break;
			}
			if (this.skillTreeProgressGeared.branches[branchIndex][i] == 0)
			{
				break;
			}
			int num2 = this.skillTreeProgressGeared.branches[branchIndex][i] - 1;
			this.skillTreeProgressTotal.branches[branchIndex][i] = num2;
			SkillTreeNode node2 = this.data.skillTree.branches[branchIndex][i];
			this.SetSkillTreeNodeLevel(node2, num2);
		}
		TutorialManager.UpgradedSkill();
	}
}
