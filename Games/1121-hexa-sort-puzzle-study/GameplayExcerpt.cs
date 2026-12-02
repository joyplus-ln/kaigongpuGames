// Hexa Sort Puzzle · 六边形筹码归类 · BoardController.TransferDoubleCells
// 数量取自源堆顶段长度，逐个从上到下取出，目标高度按原目标堆数量与本次序号递增。
private void TransferDoubleCells(HexaColumn cell1, HexaColumn cell2)
{
    int sizeOfColumn1 = cell1.cellColorList.Count;
    //cell2 to cell1
    int sizeOfLastPart2 = cell2.currentHexaColumnData.columnDataList[cell2.currentHexaColumnData.columnDataList.Count - 1].columnValue;

    int sizeOfColumn2 = cell2.cellColorList.Count;

    for (int i = 0; i < sizeOfLastPart2; i++)
    {
        cell2.hexaCellList[sizeOfColumn2 - 1 - i].transform.SetParent(cell1.transform);
        //cell2.hexaCellList[sizeOfColumn2 - sizeOfLastPart2 + i].transform.localPosition = new Vector3(0, 0.25f * (1 + i + sizeOfColumn1), 0);
        MoveCell(cell2.hexaCellList[sizeOfColumn2 - 1 - i].transform, new Vector3(0, 0.25f * (1 + i + sizeOfColumn1), 0), i, sizeOfLastPart2 - 1, cell1, cell2);
    }
}
