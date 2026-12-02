// 匹配消除 1000 关 · Trail Tile Workshop · LevelController.CheckMatchTile
// 找到第一个达到三枚的种类时立即清空对应的三个数组元素，稍后再播放消除处理。
bool CheckMatchTile()
{
    int[] typeCount = new int[TileAmount.Count];
    for (int i = 0; i < tilesInBar.Length; i++)
    {
        if (tilesInBar[i] != null)
        {
            int tileType = tilesInBar[i].GetComponent<Tile>().tileType;
            typeCount[TypeInBar.IndexOf(tileType)]++;
            if (typeCount[TypeInBar.IndexOf(tileType)] == 3)
            {
                GameObject[] objs = new GameObject[3]; 
                int count = 0;
                for (int j = 0; j < tilesInBar.Length; j++)
                {
                    if (count < 3 && tilesInBar[j] != null && tilesInBar[j].GetComponent<Tile>().tileType == tileType)
                    {
                        objs[count] = tilesInBar[j].gameObject;
                        tilesInBar[j] = null;
                        count++;
                    }
                }
                typeCount[TypeInBar.IndexOf(tileType)] = 0;
                StartCoroutine(DisableTileInBar(0.3f, objs));
                return true;
            }
        }   
    }
    return false;
}
