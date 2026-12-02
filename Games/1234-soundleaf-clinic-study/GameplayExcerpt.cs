// Soundleaf Clinic · 耳科诊所 · LevelManager.CheckIfItemIsfinishedAndGoToNextPhase
// 还有后续阶段就启动切换协程，最后一阶段则显示下一位患者按钮。
public void CheckIfItemIsfinishedAndGoToNextPhase(HoldItemOverItem item)
{
	if (item.CheckIfAllItemsAreFinished() && CheckIfPhaseIsFinished())
	{
		if (currentPhase < phaseQuests.Count - 1)
		{
			StartCoroutine("GoToNextPhaseCoroutine");
		}
		else
		{
			nextPatientButton.SetActive(true); // Ako smo zavrsili sve faze prikazujemo nextphase button
		}
	}
}
