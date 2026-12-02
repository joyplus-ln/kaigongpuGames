// Hexa Hug 六角抱抱叠 · BoardController.RemoveElementInTop
// 首个动效完成时按顶部段长记目标进度，最后一个结束时才同步移除数据并刷新顶部颜色。
private void RemoveElementInTop(Transform element, int queue, int lastQueue, HexaColumn cell)
{
    element.DOScale(Vector3.zero, 0.15f).SetDelay((float)queue * 0.15f).SetEase(Ease.Linear).OnComplete(() =>
    {
        AudioManager.instance.columnSellSfx.Play();
        int dataCount = cell.currentHexaColumnData.columnDataList.Count;
        int topSize = cell.currentHexaColumnData.columnDataList[dataCount - 1].columnValue;
        if (queue == 0)
        {
            if (!clearHexaColumVfx1.gameObject.activeSelf)
                clearHexaColumVfx1.gameObject.SetActive(true);
            clearHexaColumVfx1.transform.position = element.position;
            clearHexaColumVfx1.Play();
            flyingStar.SpawnStar(element.position);
            GameManager.instance.boardGenerator.currentGoalNumber += topSize;
            GameManager.instance.uiManager.gameView.UpdateGoalBar();
        }


        if (queue == lastQueue)
        {


            if (cell.currentHexaColumnData.columnDataList.Count == 1)
            {
                if (!clearHexaColumVfx2.gameObject.activeSelf)
                    clearHexaColumVfx2.gameObject.SetActive(true);
                clearHexaColumVfx2.transform.position = element.position;
                clearHexaColumVfx2.Play();
            }

            for (int i = 0; i < topSize; i++)
            {
                //Destroy(cell.hexaCellList[cell.hexaCellList.Count - 1].gameObject);
                GameManager.instance.poolManager.RemoveHexaCell(cell.hexaCellList[cell.hexaCellList.Count - 1]);
                cell.hexaCellList.RemoveAt(cell.hexaCellList.Count - 1);
                cell.cellColorList.RemoveAt(cell.cellColorList.Count - 1);

            }

            cell.currentHexaColumnData.columnDataList.RemoveAt(cell.currentHexaColumnData.columnDataList.Count - 1);


            if (cell.hexaCellList.Count == 0)
            {
                //Debug.Log("CLEAR ALL ELEMENT");
                cell.topColorID = -1;
                RemoveEmptyElements();
            }
            else
            {
                cell.topColorID = cell.currentHexaColumnData.columnDataList[cell.currentHexaColumnData.columnDataList.Count - 1].colorID;
            }

            if (GameManager.instance.boardGenerator.currentGoalNumber >= GameManager.instance.boardGenerator.goalNumber)
            {
                GameManager.instance.ShowGameWin();
            }
            else
            {
                RefreshAllNearCells();
                CleanHexaMap();
            }

        }



    });
}
