// 方块爱消除 TileMatch · Harbor Tile Workshop · LevelController.PutTileToBar
// 进槽时保存原位置和父物体，并关闭牌的可选状态，供移动与撤销流程使用。
public void PutTileToBar(GameObject tile)
{
    for (int i = 0; i < tilesInBar.Length; i++)
    {
        if(tilesInBar[i] == null)
        {
            UndoPos = new Vector3(tile.transform.localPosition.x, tile.transform.localPosition.y, tile.transform.localPosition.z);
            oldParent = tile.transform.parent;
            tile.transform.parent = bar;
            tile.GetComponent<Tile>().isActive = false;
            tilesInBar[i] = tile.transform;
            undoIndex = i;
            StartCoroutine(MoveTileToBar(0.5f, tilesInBar[i], new Vector3(-450 + i * 150, 0)));
            if (!TypeInBar.Contains(tile.GetComponent<Tile>().tileType))
            {
                TypeInBar.Add(tile.GetComponent<Tile>().tileType);
            }
            break;
        }
    }
    if(CheckMatchTile())
    {
        if(countWinVoice >= 2)
        {
            countWinVoice = 0;
            int voice = Random.Range(1, 3);
            //AudioManager.instance.Play("Voice" + voice);
        }
        countWinVoice++;
    }
    else
    {
        if (countVoice > 3)
        {
            countVoice = 0;
            int voice = Random.Range(3, 5);
            //AudioManager.instance.Play("Voice" + voice);
        }
        countVoice++;
    }    
}
