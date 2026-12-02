// Farm Defense: Survival Z · 农场种植与防守 · FieldLand.CheckPlantComplite
// 第二阶段或 AI 作业要求对应田块清零，其他情况下剩余不超过两块时派发自动完成事件。
public bool CheckPlantComplite(StatusField status)
{
    int tempCount = lands.Count(x => x.StatusLand == status);
    isComplite = true;
    if (status == StatusField.Stage2 || isTriggerAI)
    {
        if (tempCount > 0)
            isComplite = false;
    }
    else
    {
        //if (isTriggerAI)
        //{
        //    if (tempCount > 0)
        //        isComplite = false;
        //}
        //else
        {
            if (tempCount > 2)
                isComplite = false;
            else
            {
                //Debug.Log("=> CheckPlantComplite " + status + tempCount);
                for (int i = 0; i < lands.Length; i++)
                {
                    if (lands[i].StatusLand == status)
                    {
                        this.PostEvent(EventID.OnAutoComplite, new MessagerAutoComplite { fieldLand = this, status = status, land = lands[i] });
                    }
                }
            }
        }

    }
    return isComplite;
}
