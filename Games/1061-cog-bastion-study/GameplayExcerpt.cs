// Cog Bastion · 齿轮堡垒 · GearDragItem.OnEndDrag
// 锁格或余额不足时退回。已激活的同级能量齿轮可合并，普通购买需要空格。
public void OnEndDrag(PointerEventData eventData)
{
    if (!isDrag) return;

    if (GearDragIcon != null) {
        GearDragIcon.gameObject.SetActive(false);
        //StartCoroutine(MoveBackAndHide(GearDragIcon, ParentItem, 2f));
    }


    BaseGear nearest = FindNearestValidGear(eventData);

    if (nearest == null||nearest.isLock)
    {
        // khong co gear gan nhat
        ResetToOriginalPosition();
        EndDragUI();
        SoundControl.Instance.PlayOther(SoundControl.Instance.Aud_Waring);
        return;
    }

    bool enoughCoin = GameControl.Instance.Coin >= CoinBuyGear;
    bool isEnergyNumberMerge = nearest.isActive
        && nearest.typeGear == typeGear.EnergyNumber
        && typeGear == typeGear.EnergyNumber
        && LevelGear == nearest.LevelGear;

    if (isEnergyNumberMerge)
    {
        if (enoughCoin)
        {         //2 gear number cung level
            GameControl.Instance.SpawMergeGear(nearest, typeGear);
            GameControl.Instance.CHangeCoin(-CoinBuyGear);
            FinishDragSuccess();
            SoundControl.Instance.PlayGear();
        }
        else
        {      //2 gear number cung level nhung khong du tien
            ResetToOriginalPosition();
            SoundControl.Instance.PlayOther(SoundControl.Instance.Aud_Waring);
        }
        EndDragUI();
        return;
    }
    else
    {
        // Trường hợp spawn bình thường
        if (!nearest.isActive && enoughCoin)
        {
            GameControl.Instance.CHangeCoin(-CoinBuyGear);
            GameControl.Instance.SpawGear(nearest, typeGear,LevelGear);
            FinishDragSuccess();

        }
        else
        {
            ResetToOriginalPosition();
            SoundControl.Instance.PlayOther(SoundControl.Instance.Aud_Waring);
        }
        EndDragUI();
    }

    SoundControl.Instance.PlayGear();
}
