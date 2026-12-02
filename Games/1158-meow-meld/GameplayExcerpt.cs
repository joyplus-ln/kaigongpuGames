// Meow Meld 合出喵王 · GameManager.IEAutoMerge
// 强化模式每次合并后从头扫描，普通模式遍历结束后只扣一次自动合并次数。
private IEnumerator IEAutoMerge()
{
    _stopSpawnBeast = true;
//   _uiMgr.DisableBtnSpawn();
checkpoint:;

    for (int i = 0; i < _listBeatTraning.Count - 1; i++)
    {
        if (_listBeatTraning[i].GetData() != null)
        {
            for (int j = i + 1; j < _listBeatTraning.Count; j++)
            {
                if (_listBeatTraning[j].GetData() != null)
                {
                    if (_listBeatTraning[i].GetData().ID == _listBeatTraning[j].GetData().ID)
                    {
                        _listBeatTraning[i].OnUpgradeBeast();
                        _listBeatTraning[j].SetEmptySlot();

                        if (_isBoostAutoMerge)
                        {
                            _imgBeastDrag.transform.localScale = Vector3.zero;
                            yield return new WaitForSeconds(0.7f);
                            goto checkpoint;
                        }

                    }
                }
            }
        }
    }

    if (!_isBoostAutoMerge)
    {
        _totalAutoMerge--;
        _imgBeastDrag.transform.localScale = Vector3.zero;
        PlayerPrefs.SetInt(StringDefine.AUTO_MERGE, _totalAutoMerge);
        yield return new WaitForSeconds(0.7f);

    }

    _stopSpawnBeast = false;
    this.SetActiveAutoMerge();
    _uiMgr.CheckInteracBtnSpawn();
}
