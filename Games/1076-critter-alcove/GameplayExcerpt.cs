// Critter Alcove · 动物小院 · GameManager.MergeItem
// 匹配物件停用并从槽位列表删除后，重新检查低位槽并重置待选物件状态。
IEnumerator MergeItem(int i)
{
    yield return new WaitForSeconds(0.7f);
    if (collectedList.Count > 0)
    {
        collectedList.ElementAt(i).GetComponent<ItemId>().isInTileBar = false;
        collectedList.ElementAt(i + 2).GetComponent<ItemId>().isInTileBar = false;
        collectedList.ElementAt(i).transform.DOMove(collectedList.ElementAt(i + 1).transform.position, 0.1f);
        collectedList.ElementAt(i + 2).transform.DOMove(collectedList.ElementAt(i + 1).transform.position, 0.1f);   
        for (int j = 0; j < collectedList.Count; j++)
        {
            collectedList[j].SetActive(false);
            tileBar.Remove(collectedList[j]);
        }               
        SoundManager.Instance.PlayEffect(SoundList.sound_sfx_match_items);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeLongBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        GameObject matchVfx = Instantiate(match3ExplosionVFX, new Vector3(collectedList.ElementAt(i + 1).transform.position.x, collectedList.ElementAt(i + 1).transform.position.y + 0.36f, collectedList.ElementAt(i + 1).transform.position.z + 0.15f), Quaternion.identity);
        matchVfx.transform.parent = targetBar.transform.GetChild(i + 1).transform;            
        collectedList.Clear();
        isMerging = false;
        CheckLowTileBar();
        ResetListItems();
        isMatch = false;
    }
}
