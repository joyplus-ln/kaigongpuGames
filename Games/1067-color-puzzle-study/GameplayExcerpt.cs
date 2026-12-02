// 益智色彩谜题 · Color Canvas Workshop · BrickManager.MergeBrickGroup
// 沿当前区域的每格搜集相邻色组，合并格子记录后把每块砖的归属改为新组。
public void MergeBrickGroup()
{
    HashSet<Vector2Int> checkFlag = new HashSet<Vector2Int>();

    //init flag
    for (int i = 0; i < currentBrickData.listBricksID.Count; i++)
    {
        checkFlag.Add(currentBrickData.listBricksID[i]);
    }

    List<BrickData> brickDatas = new List<BrickData>();

    for (int i = 0; i < currentBrickData.listBricksID.Count; i++)
    {
        List<Brick> bricksOutline = GetNeighborBricks(currentBrickData.listBricksID[i], ref checkFlag);

        for (int j = 0; j < bricksOutline.Count; j++)
        {
            if (bricksOutline[j].ColorType == ColorType && !brickDatas.Contains(bricksOutline[j].brickData))
            {
                //flag group
                brickDatas.Add(bricksOutline[j].brickData);
            }
        }
    }

    brickDatas.Add(currentBrickData);

    //merge group
    BrickData newBrickData = new BrickData();
    newBrickData.colorType = ColorType;

    for (int i = 0; i < brickDatas.Count; i++)
    {
        this.brickDatas.Remove(brickDatas[i]);
        newBrickData.listBricksID.AddRange(brickDatas[i].listBricksID);
    }

    for (int i = 0; i < newBrickData.listBricksID.Count; i++)
    {
        brickMap[newBrickData.listBricksID[i]].SetParent(newBrickData);
    }

    //clear list empty
    //for (int i = this.brickDatas.Count - 1; i >= 0; i--)
    //{
    //    if (this.brickDatas[i].listBricksID.Count == 0)
    //    {
    //        this.brickDatas.RemoveAt(i);
    //    }
    //}

    this.brickDatas.Remove(currentBrickData);
    this.brickDatas.Add(newBrickData);
}
