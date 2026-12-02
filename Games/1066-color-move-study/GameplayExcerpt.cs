// 色块挪动消除 · Color Shift Workshop · BoardManager.CheckGateAbsorption
// 先按颜色缩小候选范围，拼块通过自身的出口检查后才启动吸入协程。
private void CheckGateAbsorption()
{
    if (currentBlock == null || gateList == null || gateList.Count == 0) return;
    //Debug.Log("Checking gate absorption : " + gateList.Count);


    var matchingGates = gateList.Where(gate => gate != null && gate.colorId == currentBlock.colorId).ToList();
    //Debug.Log("COUNT MATCHING " + matchingGates.Count + " " + currentBlock.colorId);

    for (int i = 0; i < matchingGates.Count; i++)
    {
        Gate gate = matchingGates[i];
        //Debug.Log("COUNT MATCHING " + matchingGates[i].colorId);
        if (currentBlock.CanBeAbsorbedByGate(gate))
        {
            //Debug.Log("Block can be absorbed by gate " + gate.transform.position);
            StartCoroutine(AbsorbBlockToGate(currentBlock, gate));
            return;
        }
        else
        {

        }
    }
}
