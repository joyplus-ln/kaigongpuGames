// Whisklight Workshop · 蛋糕二合装修 · ItemController.OnMerge
// 进阶物品按合并目标 ID 生成，已有生产器的剩余产出会参与新库存计算。
public void OnMerge()// Xử lý khi hợp nhất vật phẩm
{
    placeHolderParent.GetIItem().SetActiveItemEff(ITEM_EFFECT.effCanMerge, false);
    ChangePointAfterDrag(true);
    DataController.Instance.CheckCurrentUnlockChest(itemData.InstanceID);
    BoardController.RemoveIngameItemData(itemData);
    IngameItemData newItem = new IngameItemData(itemDataBase.MergeID, itemData.Point) { ITEM_STATUS = ITEM_STATUS.NONE };
    ItemDataBase newItemDataBase = GetItemDataBase(newItem.ID);
    AudioController.Instance.PlaySfx("sfx_merge_0" + (Mathf.Min(itemDataBase.ItemLevel, 8)));
    if (newItemDataBase.CanDropItem())
    {
        if (itemDataBase.ItemType == 1)
        {
            var isType2 = newItemDataBase.ItemType == 2;
            newItem.Stack = isType2 ? 1 : newItemDataBase.MaxStack;
            newItem.CurrentItemCandrop = isType2 ? newItemDataBase.NumberDropPerStack : newItemDataBase.MaxItemCanDrop();
        }
        else
        {
            newItem.Stack = (int)((placeHolderParent.GetChildIngameItemData().CurrentItemCandrop + itemData.CurrentItemCandrop) / itemDataBase.NumberDropPerStack);
            if (newItem.Stack == 0)
                newItem.Stack = 1;
            newItem.CurrentItemCandrop = newItem.Stack * newItemDataBase.NumberDropPerStack;
        }
        newItem.DropItemTimeStamp = GlobalTimer.Instance.GetUnixTimeStampNow();
        newItem.DropItemPoint = newItemDataBase.DropItemPoint.CloneJson();
    }
    BoardController.AddIngameItemData(newItem);
    placeHolderParent.GetIItem().OnRemove();
    SetUpData(newItem);
    parentToReturnTo.SetIItem(null);
    CheckSealCarton();
    DOSpawnAnimation();
    OnReSelectItem();
    CheckDropItemAfterMerge(newItemDataBase);
    RemovePlaceHolder();
    OnTick();
    SetActiveMergeEff();
    MessageManager.Instance.SendMessage(new Message(TeeMessageType.OnItemOnBoardChange));
    MessageManager.Instance.SendMessage(new Message(TeeMessageType.OnMerge));
    if (!DataController.Instance.IsDoneTutorial("202_4_5") && newItem.ID == "202_4_5")
    {
        GamePlayController.Instance.Spawn202_4_5();
    }
    DataController.Instance.CheckGetReward(newItem.ID, newItemDataBase.ItemLevel);

}
