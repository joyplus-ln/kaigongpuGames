// Town Lumber · 城镇建设者伐木场 · CharacterSc.CollectWoodPiece
// 没有空展示槽时把木材叠到最后一格，村民还会触发卸货。
public void CollectWoodPiece(CollectablePieceSc woodPiece)
{
    //float time = Random.Range(.35f, .7f);
    //woodPiece.Collect(woodPiecePos,time);
    //counter.Invoke("AddWoodPiece", time);
    if (isPlayer)
    {
        counter.AddWoodPiece();
    }
    else
    {
        citizenController.woodCounter++;
    }


    bool collected = false;
    foreach (Transform pos in woodPiecesHandler)
    {
        if (pos.childCount==0)
        {
            woodPiece.Collect(pos,Vector3.one);
            collected = true;
            break;
        }
    }
    if (!collected)
    {
        woodPiece.Collect(woodPiecesHandler.GetChild(woodPiecesHandler.childCount-1),Vector3.one);
        if (!isPlayer)
        {
            //CALL DISCHARGE RESOURCES
            citizenController.DischargeWood();
        }
    }
}
