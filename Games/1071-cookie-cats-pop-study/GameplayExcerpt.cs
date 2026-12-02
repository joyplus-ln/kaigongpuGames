// Cookie Cats Pop · Clusters.BuildClusterFromTile2
// 每一层先记录本层命中的邻格，再从允许继续连通的格子递归，并把层数一并记入命中记录。
private static void BuildClusterFromTile2(int tileIndex, Board board, List<Clusters.ClusterHit> cluster, int level, bool matchAny)
{
	Tile tile = board.GetTile(tileIndex);
	List<Tile> list = new List<Tile>();
	foreach (Tile tile2 in tile.GetNeighbours())
	{
		if (!(tile2.Piece == null))
		{
			if (!Clusters.ClusterContainsTile(tile2.Index, cluster))
			{
				if (!Clusters.ignoreTiles.Contains(tile2.Index))
				{
					if (matchAny || Clusters.TileCanBeClustered(tile2, tile.Piece))
					{
						cluster.Add(new Clusters.ClusterHit
						{
							tileIndex = tile2.Index,
							step = level
						});
						Clusters.ignoreTiles.Add(tile.Index);
						if (Clusters.TileCanClusterFurther(tile2))
						{
							list.Add(tile2);
						}
					}
				}
			}
		}
	}
	foreach (Tile tile3 in list)
	{
		Clusters.BuildClusterFromTile2(tile3.Index, board, cluster, level + 1, matchAny);
	}
}
