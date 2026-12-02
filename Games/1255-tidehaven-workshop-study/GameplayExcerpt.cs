// Tidehaven Workshop · 生存岛 · ResourceConverterBuildingBehavior.ConvertingCoroutine
// 缺少原料或产出仓满时暂停加工。加工被重置时不发放成品。
private IEnumerator ConvertingCoroutine()
{
    WaitForSeconds pointTwoSeconds = new WaitForSeconds(0.2f);
    while (true)
    {
        if (outStorage.IsFull() || inStorage.IsEmpty() || !inStorage.HasResources(recipe))
        {
            outStorageResourceCanvas.ResourceUIList[0].SetFillState(0f);

            yield return pointTwoSeconds;
            continue;
        }

        outStorageResourceCanvas.ResourceUIList[0].SetFillState(0f);

        inStorage.RemoveResource(recipe);

        isConversionActive = true;

        float time = 0f;
        do
        {
            yield return null;

            if (shouldResetConversion) break;

            time += Time.deltaTime;

            float progress = time / conversionDuration;
            outStorageResourceCanvas.ResourceUIList[0].SetFillState(progress);
        }
        while (time <= conversionDuration);

        if(shouldResetConversion)
        {
            shouldResetConversion = false;
        } 
        else
        {
            outStorage.AddResources(recipe.ResultResourceType);
        }

        isConversionActive = false;
    }
}
