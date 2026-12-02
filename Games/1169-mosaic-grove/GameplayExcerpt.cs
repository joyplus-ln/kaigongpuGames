// Mosaic Grove · 拼图小径 · PuzzlePiece.ConnectTo
// 双方都属于组时把源组转入目标组，若都没有组就新建一个并加入两片。
public void ConnectTo(PuzzlePiece target)
{
    PuzzlePieceCluster cluster = Cluster;
    PuzzlePieceCluster targetCluster = target.Cluster;
    Vector2 direction = Polygon.location - target.Polygon.location;
    MoveTo(target.transform.position + (Vector3)direction * puzzle.PuzzlePieceWorldSize, true);

    // If both this and target have clusters.
    if (cluster != null && targetCluster != null)
    {
        List<PuzzlePiece> clusterPizzlePieces = new List<PuzzlePiece>(cluster.PuzzlePieces);
        puzzle.ClearCluster(cluster);

        foreach (PuzzlePiece piece in clusterPizzlePieces)
        {
            piece.JoinCluster(targetCluster);
        }
    }
    // If part of cluster, snap puzzlePiece to this.
    else if (cluster != null)
    {
        target.JoinCluster(cluster);
    }
    // If target is cluster, attach this to it.
    else if (targetCluster != null)
    {
        JoinCluster(targetCluster);
    }
    // Or just create new cluster.
    else
    {
        cluster = puzzle.CreateCluster();

        JoinCluster(cluster);
        target.JoinCluster(cluster);
    }
}
