// Pocket Find 口袋寻物 · GameControl.ClickOBJ
// 场景物体数组和底部目标列表共用索引，只有对象实例匹配时才更新对应条目。
public void ClickOBJ(GameObject _obj)
{
    SoundManager.Instance.PlayTrue();

    for (int i = 0; i < arrItem.Length; i++)
    {
        if (_obj.Equals(arrItem[i]))
        {
            // Destroy(_obj);
            ListItemClick[i].ActiveItem();
            AddEfect(_obj.transform.position);
            CheckWin();

            break;
        }
    }
}
